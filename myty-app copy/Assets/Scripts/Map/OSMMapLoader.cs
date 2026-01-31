using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class OSMMapLoader : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform mapContainer;
    [SerializeField] private RectTransform tilesParent;

    [Header("Map Settings")]
    [SerializeField] private int initialZoom = 17;
    [SerializeField] private double initialLat = 50.0875;
    [SerializeField] private double initialLng = 14.4213;
    [SerializeField] private int bufferTiles = 2;

    [Header("Tile Provider")]
    [SerializeField] private TileProvider tileProvider = TileProvider.CartoDark;

    public enum TileProvider
    {
        OpenStreetMap,
        CartoVoyager,
        CartoDark,
        CartoLight
    }

    public int CurrentZoom => _currentZoom;
    public double CenterLat => _centerLat;
    public double CenterLng => _centerLng;
    public float TileSize => _tileSize;

    public event Action OnMapUpdated;

    private int _currentZoom;
    private double _centerLat;
    private double _centerLng;
    private float _tileSize = 256f;
    private int _gridWidth;
    private int _gridHeight;
    private Vector2 _screenSize;

    // Tile management
    private Dictionary<string, Texture2D> _tileCache = new();
    private Dictionary<Vector2Int, TileData> _loadedTiles = new();
    private Queue<TileData> _tilePool = new();
    private List<GameObject> _oldTilesToDestroy = new();

    private Canvas _parentCanvas;
    private CancellationTokenSource _loadCts;
    private int _loadGeneration;

    // Track current tile range
    private int _currentCenterTileX;
    private int _currentCenterTileY;
    private Vector2 _tileOffset;

    // Disk cache
    private string _diskCachePath;

    private class TileData
    {
        public GameObject GameObject;
        public RawImage RawImage;
        public RectTransform RectTransform;
        public Vector2Int TileCoord;
        public bool IsLoaded;
    }

    private void Awake()
    {
        _parentCanvas = GetComponentInParent<Canvas>();
        if (_parentCanvas == null)
            _parentCanvas = FindFirstObjectByType<Canvas>();

        _loadCts = new CancellationTokenSource();

        // Initialize disk cache path
        _diskCachePath = Path.Combine(Application.persistentDataPath, "MapTileCache");
        if (!Directory.Exists(_diskCachePath))
            Directory.CreateDirectory(_diskCachePath);
    }

    private void Start()
    {
        _currentZoom = initialZoom;
        _centerLat = initialLat;
        _centerLng = initialLng;

        CalculateGridSize();
        UpdateTiles(forceReload: true);

        // Periodically retry failed tiles
        InvokeRepeating(nameof(RetryFailedTiles), 2f, 2f);
    }

    private void RetryFailedTiles()
    {
        var tilesToRetry = new List<(TileData tile, int x, int y)>();

        foreach (var kvp in _loadedTiles)
        {
            var tile = kvp.Value;
            if (!tile.IsLoaded && tile.RawImage != null)
            {
                tilesToRetry.Add((tile, kvp.Key.x, kvp.Key.y));
            }
        }

        if (tilesToRetry.Count > 0)
        {
            _ = LoadTilesAsync(tilesToRetry);
        }
    }

    private void OnRectTransformDimensionsChange()
    {
        if (_screenSize != GetContainerSize())
        {
            CalculateGridSize();
            UpdateTiles(forceReload: true);
        }
    }

    private Vector2 GetContainerSize()
    {
        if (mapContainer == null) return new Vector2(Screen.width, Screen.height);

        Vector3[] corners = new Vector3[4];
        mapContainer.GetWorldCorners(corners);

        float width = Vector3.Distance(corners[0], corners[3]);
        float height = Vector3.Distance(corners[0], corners[1]);

        if (width < 1 || height < 1)
            return mapContainer.rect.size;

        if (_parentCanvas != null && _parentCanvas.renderMode != RenderMode.WorldSpace)
        {
            float scaleFactor = _parentCanvas.scaleFactor;
            if (scaleFactor > 0)
            {
                width /= scaleFactor;
                height /= scaleFactor;
            }
        }

        return new Vector2(width, height);
    }

    private void CalculateGridSize()
    {
        _screenSize = GetContainerSize();
        _gridWidth = Mathf.CeilToInt(_screenSize.x / _tileSize) + (bufferTiles * 2) + 1;
        _gridHeight = Mathf.CeilToInt(_screenSize.y / _tileSize) + (bufferTiles * 2) + 1;
        if (_gridWidth % 2 == 0) _gridWidth++;
        if (_gridHeight % 2 == 0) _gridHeight++;
    }

    public void Pan(Vector2 deltaPixels)
    {
        // Convert pixel delta to lat/lng delta
        double scale = 360.0 / (_tileSize * (1 << _currentZoom));
        double dLng = -deltaPixels.x * scale;
        double dLat = deltaPixels.y * scale * Math.Cos(_centerLat * Math.PI / 180.0);

        _centerLat = Math.Clamp(_centerLat + dLat, -85.0511, 85.0511);
        _centerLng = ((_centerLng + dLng + 180) % 360 + 360) % 360 - 180;

        // Just update tile positions - fast, no async
        UpdateTilePositions();

        // Always notify so markers update position
        OnMapUpdated?.Invoke();
    }

    private void UpdateTilePositions()
    {
        var (centerTileX, centerTileY) = LatLngToTile(_centerLat, _centerLng, _currentZoom);

        // Calculate sub-tile offset
        var (tileLat, tileLng) = TileToLatLng(centerTileX, centerTileY, _currentZoom);
        var (nextTileLat, nextTileLng) = TileToLatLng(centerTileX + 1, centerTileY + 1, _currentZoom);

        // Subtract 0.5 to account for tile pivot being at center (0.5, 0.5) not corner (0, 0)
        float subTileX = (float)((_centerLng - tileLng) / (nextTileLng - tileLng) - 0.5) * _tileSize;
        float subTileY = (float)((_centerLat - tileLat) / (nextTileLat - tileLat) - 0.5) * _tileSize;

        _tileOffset = new Vector2(-subTileX, subTileY);

        // Check if we need to load new tiles (center tile changed)
        if (centerTileX != _currentCenterTileX || centerTileY != _currentCenterTileY)
        {
            _currentCenterTileX = centerTileX;
            _currentCenterTileY = centerTileY;
            UpdateTiles(forceReload: false);
        }
        else
        {
            // Just reposition existing tiles - very fast
            RepositionTiles();
        }
    }

    private void RepositionTiles()
    {
        int halfWidth = _gridWidth / 2;
        int halfHeight = _gridHeight / 2;

        foreach (var kvp in _loadedTiles)
        {
            var tile = kvp.Value;
            if (tile.RectTransform == null) continue;

            int gridX = tile.TileCoord.x - _currentCenterTileX + halfWidth;
            int gridY = tile.TileCoord.y - _currentCenterTileY + halfHeight;

            float posX = (gridX - halfWidth) * _tileSize + _tileOffset.x;
            float posY = (halfHeight - gridY) * _tileSize + _tileOffset.y;

            tile.RectTransform.anchoredPosition = new Vector2(posX, posY);
        }
    }

    private void UpdateTiles(bool forceReload)
    {
        var (centerTileX, centerTileY) = LatLngToTile(_centerLat, _centerLng, _currentZoom);
        _currentCenterTileX = centerTileX;
        _currentCenterTileY = centerTileY;

        int halfWidth = _gridWidth / 2;
        int halfHeight = _gridHeight / 2;

        // Calculate needed tile range
        int minX = centerTileX - halfWidth;
        int maxX = centerTileX + halfWidth;
        int minY = centerTileY - halfHeight;
        int maxY = centerTileY + halfHeight;

        // Find tiles to remove (outside new range)
        var tilesToRemove = new List<Vector2Int>();
        foreach (var kvp in _loadedTiles)
        {
            var coord = kvp.Key;
            if (forceReload || coord.x < minX || coord.x > maxX || coord.y < minY || coord.y > maxY)
            {
                tilesToRemove.Add(coord);
            }
        }

        // Return tiles to pool
        foreach (var coord in tilesToRemove)
        {
            if (_loadedTiles.TryGetValue(coord, out var tile))
            {
                tile.IsLoaded = false;
                tile.RawImage.texture = null;
                tile.RawImage.color = Color.clear;
                _tilePool.Enqueue(tile);
                _loadedTiles.Remove(coord);
            }
        }

        // Calculate offset (subtract 0.5 to account for tile pivot being at center)
        var (tileLat, tileLng) = TileToLatLng(centerTileX, centerTileY, _currentZoom);
        var (nextTileLat, nextTileLng) = TileToLatLng(centerTileX + 1, centerTileY + 1, _currentZoom);
        float subTileX = (float)((_centerLng - tileLng) / (nextTileLng - tileLng) - 0.5) * _tileSize;
        float subTileY = (float)((_centerLat - tileLat) / (nextTileLat - tileLat) - 0.5) * _tileSize;
        _tileOffset = new Vector2(-subTileX, subTileY);

        // Add/update tiles in range
        var tilesToLoad = new List<(TileData tile, int x, int y)>();

        for (int tileX = minX; tileX <= maxX; tileX++)
        {
            for (int tileY = minY; tileY <= maxY; tileY++)
            {
                var coord = new Vector2Int(tileX, tileY);

                int gridX = tileX - centerTileX + halfWidth;
                int gridY = tileY - centerTileY + halfHeight;

                float posX = (gridX - halfWidth) * _tileSize + _tileOffset.x;
                float posY = (halfHeight - gridY) * _tileSize + _tileOffset.y;

                if (_loadedTiles.TryGetValue(coord, out var existingTile))
                {
                    // Just reposition
                    existingTile.RectTransform.anchoredPosition = new Vector2(posX, posY);
                }
                else
                {
                    // Get or create tile
                    TileData tile = GetOrCreateTile();
                    tile.TileCoord = coord;
                    tile.IsLoaded = false; // Reset loaded state
                    tile.RectTransform.anchoredPosition = new Vector2(posX, posY);
                    _loadedTiles[coord] = tile;

                    tilesToLoad.Add((tile, tileX, tileY));
                }
            }
        }

        // Load new tiles async
        if (tilesToLoad.Count > 0)
        {
            _ = LoadTilesAsync(tilesToLoad);
        }

        OnMapUpdated?.Invoke();
    }

    private TileData GetOrCreateTile()
    {
        if (_tilePool.Count > 0)
        {
            return _tilePool.Dequeue();
        }

        var tileGO = new GameObject("Tile");
        tileGO.transform.SetParent(tilesParent, false);

        var rectTransform = tileGO.AddComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(_tileSize, _tileSize);
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);

        var rawImage = tileGO.AddComponent<RawImage>();
        rawImage.color = Color.clear;

        return new TileData
        {
            GameObject = tileGO,
            RawImage = rawImage,
            RectTransform = rectTransform,
            IsLoaded = false
        };
    }

    private async Task LoadTilesAsync(List<(TileData tile, int x, int y)> tiles)
    {
        // Don't cancel previous loads - let them complete
        // Each tile tracks its own validity
        var tasks = new List<Task>();
        foreach (var (tile, x, y) in tiles)
        {
            tasks.Add(LoadSingleTile(tile, x, y));
        }

        try
        {
            await Task.WhenAll(tasks);
        }
        catch (OperationCanceledException) { }
    }

    private async Task LoadSingleTile(TileData tile, int x, int y)
    {
        if (tile == null || tile.RawImage == null) return;
        if (tile.IsLoaded) return; // Already loaded

        int zoom = _currentZoom; // Capture current zoom
        int maxTile = 1 << zoom;
        int wrappedX = ((x % maxTile) + maxTile) % maxTile;

        if (y < 0 || y >= maxTile)
        {
            if (tile.RawImage != null)
            {
                tile.RawImage.color = new Color(0.7f, 0.85f, 0.95f);
                tile.IsLoaded = true;
            }
            return;
        }

        string cacheKey = $"{tileProvider}_{zoom}_{wrappedX}_{y}";

        // Check memory cache - instant
        if (_tileCache.TryGetValue(cacheKey, out var cachedTexture))
        {
            if (tile.RawImage != null)
            {
                tile.RawImage.texture = cachedTexture;
                tile.RawImage.color = Color.white;
                tile.IsLoaded = true;
            }
            return;
        }

        // Check disk cache
        string diskCacheFile = Path.Combine(_diskCachePath, $"{cacheKey}.png");
        if (File.Exists(diskCacheFile))
        {
            try
            {
                byte[] fileData = await Task.Run(() => File.ReadAllBytes(diskCacheFile));
                if (tile.RawImage == null || tile.TileCoord.x != x || tile.TileCoord.y != y) return;

                var texture = new Texture2D(2, 2);
                if (texture.LoadImage(fileData))
                {
                    texture.wrapMode = TextureWrapMode.Clamp;
                    _tileCache[cacheKey] = texture;

                    if (tile.RawImage != null && tile.TileCoord.x == x && tile.TileCoord.y == y)
                    {
                        tile.RawImage.texture = texture;
                        tile.RawImage.color = Color.white;
                        tile.IsLoaded = true;
                    }
                    return;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Failed to load tile from disk cache: {e.Message}");
            }
        }

        // Load from network
        string url = GetTileUrl(wrappedX, y, zoom);

        try
        {
            using var request = UnityWebRequestTexture.GetTexture(url);
            request.SetRequestHeader("User-Agent", "MytyApp/1.0 Unity");
            request.timeout = 30;

            var operation = request.SendWebRequest();

            while (!operation.isDone)
            {
                await Task.Yield();
            }

            // Check if tile is still valid (not recycled)
            if (tile.RawImage == null) return;
            if (tile.TileCoord.x != x || tile.TileCoord.y != y) return; // Tile was reused

            if (request.result == UnityWebRequest.Result.Success)
            {
                var texture = DownloadHandlerTexture.GetContent(request);
                texture.wrapMode = TextureWrapMode.Clamp;
                _tileCache[cacheKey] = texture;

                // Save to disk cache (fire and forget)
                var pngData = texture.EncodeToPNG();
                _ = Task.Run(() =>
                {
                    try { File.WriteAllBytes(diskCacheFile, pngData); }
                    catch { /* ignore disk write errors */ }
                });

                if (tile.RawImage != null && tile.TileCoord.x == x && tile.TileCoord.y == y)
                {
                    tile.RawImage.texture = texture;
                    tile.RawImage.color = Color.white;
                    tile.IsLoaded = true;
                }
            }
            else
            {
                Debug.LogWarning($"Failed to load tile {wrappedX},{y} at zoom {zoom}: {request.error}");
                // Retry by not marking as loaded - will try again next update
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Tile load error: {e.Message}");
        }
    }

    private string GetTileUrl(int x, int y, int zoom)
    {
        return tileProvider switch
        {
            TileProvider.OpenStreetMap => $"https://tile.openstreetmap.org/{zoom}/{x}/{y}.png",
            TileProvider.CartoVoyager => $"https://basemaps.cartocdn.com/rastertiles/voyager/{zoom}/{x}/{y}.png",
            TileProvider.CartoDark => $"https://basemaps.cartocdn.com/dark_all/{zoom}/{x}/{y}.png",
            TileProvider.CartoLight => $"https://basemaps.cartocdn.com/light_all/{zoom}/{x}/{y}.png",
            _ => $"https://tile.openstreetmap.org/{zoom}/{x}/{y}.png"
        };
    }

    public (int x, int y) LatLngToTile(double lat, double lng, int zoom)
    {
        int x = (int)Math.Floor((lng + 180.0) / 360.0 * (1 << zoom));
        int y = (int)Math.Floor((1.0 - Math.Log(Math.Tan(lat * Math.PI / 180.0) +
                1.0 / Math.Cos(lat * Math.PI / 180.0)) / Math.PI) / 2.0 * (1 << zoom));
        return (x, y);
    }

    public (double lat, double lng) TileToLatLng(int x, int y, int zoom)
    {
        double n = Math.PI - 2.0 * Math.PI * y / (1 << zoom);
        double lat = 180.0 / Math.PI * Math.Atan(Math.Sinh(n));
        double lng = x / (double)(1 << zoom) * 360.0 - 180.0;
        return (lat, lng);
    }

    public Vector2 LatLngToLocalPosition(double lat, double lng)
    {
        double tileX = (lng + 180.0) / 360.0 * (1 << _currentZoom);
        double tileY = (1.0 - Math.Log(Math.Tan(lat * Math.PI / 180.0) +
                1.0 / Math.Cos(lat * Math.PI / 180.0)) / Math.PI) / 2.0 * (1 << _currentZoom);

        double centerTileXFrac = (_centerLng + 180.0) / 360.0 * (1 << _currentZoom);
        double centerTileYFrac = (1.0 - Math.Log(Math.Tan(_centerLat * Math.PI / 180.0) +
                1.0 / Math.Cos(_centerLat * Math.PI / 180.0)) / Math.PI) / 2.0 * (1 << _currentZoom);

        float x = (float)(tileX - centerTileXFrac) * _tileSize;
        float y = (float)(centerTileYFrac - tileY) * _tileSize;

        return new Vector2(x, y);
    }

    public void SetCenter(double lat, double lng)
    {
        _centerLat = Math.Clamp(lat, -85.0511, 85.0511);
        _centerLng = ((lng + 180) % 360 + 360) % 360 - 180;
        UpdateTilePositions();
        OnMapUpdated?.Invoke();
    }

    public void SetZoom(int zoom)
    {
        int newZoom = Mathf.Clamp(zoom, 1, 19);
        if (newZoom != _currentZoom)
        {
            _currentZoom = newZoom;
            CalculateGridSize();

            // Return all tiles to pool
            foreach (var kvp in _loadedTiles)
            {
                var tile = kvp.Value;
                tile.IsLoaded = false;
                tile.RawImage.texture = null;
                tile.RawImage.color = Color.clear;
                _tilePool.Enqueue(tile);
            }
            _loadedTiles.Clear();

            UpdateTiles(forceReload: true);
        }
    }

    public void ZoomIn() => SetZoom(_currentZoom + 1);
    public void ZoomOut() => SetZoom(_currentZoom - 1);

    public Task ZoomTo(int zoom)
    {
        SetZoom(zoom);
        return Task.CompletedTask;
    }

    public void ClearCache()
    {
        foreach (var texture in _tileCache.Values)
        {
            if (texture != null)
                Destroy(texture);
        }
        _tileCache.Clear();
    }

    public void ClearDiskCache()
    {
        if (Directory.Exists(_diskCachePath))
        {
            try
            {
                Directory.Delete(_diskCachePath, true);
                Directory.CreateDirectory(_diskCachePath);
                Debug.Log("Map tile disk cache cleared");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Failed to clear disk cache: {e.Message}");
            }
        }
    }

    public long GetDiskCacheSize()
    {
        if (!Directory.Exists(_diskCachePath)) return 0;

        long size = 0;
        foreach (var file in Directory.GetFiles(_diskCachePath))
        {
            try { size += new FileInfo(file).Length; }
            catch { /* ignore */ }
        }
        return size;
    }

    private void OnDestroy()
    {
        CancelInvoke();
        _loadCts?.Cancel();
        _loadCts?.Dispose();
        ClearCache();
    }
}

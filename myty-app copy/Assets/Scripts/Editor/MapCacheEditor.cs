using UnityEditor;
using UnityEngine;
using System.IO;

public static class MapCacheEditor
{
    [MenuItem("Tools/Map/Clear Tile Cache")]
    public static void ClearTileCache()
    {
        string cachePath = Path.Combine(Application.persistentDataPath, "MapTileCache");

        if (Directory.Exists(cachePath))
        {
            Directory.Delete(cachePath, true);
            Debug.Log($"Map tile cache cleared: {cachePath}");
        }
        else
        {
            Debug.Log("No map tile cache found");
        }
    }

    [MenuItem("Tools/Map/Show Cache Size")]
    public static void ShowCacheSize()
    {
        string cachePath = Path.Combine(Application.persistentDataPath, "MapTileCache");

        if (!Directory.Exists(cachePath))
        {
            Debug.Log("No map tile cache found");
            return;
        }

        long size = 0;
        int count = 0;
        foreach (var file in Directory.GetFiles(cachePath))
        {
            size += new FileInfo(file).Length;
            count++;
        }

        Debug.Log($"Map tile cache: {count} tiles, {size / 1024f / 1024f:F2} MB");
    }

    [MenuItem("Tools/Map/Open Cache Folder")]
    public static void OpenCacheFolder()
    {
        string cachePath = Path.Combine(Application.persistentDataPath, "MapTileCache");

        if (!Directory.Exists(cachePath))
            Directory.CreateDirectory(cachePath);

        EditorUtility.RevealInFinder(cachePath);
    }
}

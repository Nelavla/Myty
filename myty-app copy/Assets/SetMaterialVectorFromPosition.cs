using UnityEngine;

public class SetMaterialVectorFromPosition : MonoBehaviour
{
	public GameObject targetObject;
	public Material targetMaterial;
	public string vectorPropertyName = "_Vector3Property";

	void Update()
	{
		if (targetObject != null && targetMaterial != null)
		{
			Vector3 position = targetObject.transform.position;
			targetMaterial.SetVector(vectorPropertyName, position);
		}
	}
}

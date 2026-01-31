using UnityEngine;

public class YAxisDown : MonoBehaviour
{
	void Update()
	{
		// Calculate the forward direction based on the current local rotation
		Vector3 forwardDirection = transform.TransformDirection(Vector3.forward);

		// Calculate the new rotation where the Y-axis points down
		Quaternion targetRotation = Quaternion.LookRotation(forwardDirection, Vector3.down);

		// Convert the target rotation to local rotation relative to the parent
		if (transform.parent != null)
		{
			targetRotation = Quaternion.Inverse(transform.parent.rotation) * targetRotation;
		}

		// Update the object's local rotation
		transform.localRotation = targetRotation;
	}
}

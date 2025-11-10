using UnityEngine;

[DisallowMultipleComponent]
public class RoomModelPrefabMetadata : MonoBehaviour
{
    [Tooltip("Width of the prefab in meters (X axis)")]
    public float Width = 1.0f;

    [Tooltip("Depth of the prefab in meters (Z axis)")]
    public float Depth = 1.0f;

    [Tooltip("Height of the prefab in meters (Y axis)")]
    public float Height = 2.5f;

    public Vector3 GetSize()
    {
        return new Vector3(Width, Height, Depth);
    }
}

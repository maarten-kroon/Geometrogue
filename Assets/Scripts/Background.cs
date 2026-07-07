using UnityEngine;

public class Background : MonoBehaviour
{
    public static Vector3 Extents;

    private void Awake()
    {
        Extents = GetComponent<Renderer>().bounds.extents;
    }
}

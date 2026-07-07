using UnityEngine;

public class BoundsDeactivator : MonoBehaviour, IOutOfBoundsHandler
{
    public Vector2 Bounds { get; set; }

    private void Start()
    {
        var backgroundExtents = Background.Extents;
        var gameobjectSize = GetComponent<Renderer>().bounds.extents;

        Bounds = new Vector2(backgroundExtents.x + gameobjectSize.x, backgroundExtents.y + gameobjectSize.y);
    }

    public void HandleOutOfBounds(ref Vector2 position)
    {
        gameObject.SetActive(false);
    }
}

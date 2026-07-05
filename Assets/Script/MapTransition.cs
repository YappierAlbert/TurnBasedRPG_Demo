using UnityEngine;
using Unity.Cinemachine;

public class MapTransition : MonoBehaviour
{
    [SerializeField] PolygonCollider2D mapBoundry;
    CinemachineConfiner2D confiner;
    enum Direction {up, down, left, right}
    [SerializeField] Direction direction;
    
    private void Awake() {
        confiner = FindObjectOfType<CinemachineConfiner2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player")){
            confiner.BoundingShape2D = mapBoundry;
            confiner.InvalidateBoundingShapeCache();
            UpdatePlayerPosition(other.gameObject);

            MapControllerManual.Instance?.HighlightArea(mapBoundry.name);
        }
    }

    private void UpdatePlayerPosition(GameObject player){
        Vector3 newPos = player.transform.position;

        switch (direction)
        {
            case Direction.up:
                newPos.y += 2;
                break;
            case Direction.down:
                newPos.y -= 2;
                break;
            case Direction.left:
                newPos.x -= 2;
                break;
            case Direction.right:
                newPos.x += 2;
                break;
        }

        player.transform.position = newPos;
    }
}

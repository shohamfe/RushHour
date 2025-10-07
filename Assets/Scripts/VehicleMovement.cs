using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class VehicleMovement : MonoBehaviour
{
    public enum MovementAxis
    {
        Horizontal,
        Vertical
    }

    [SerializeField] private MovementAxis _axis;
    [SerializeField] private int _vehicleSize = 2;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private BoxCollider2D _boxCollider;

    private Vector3 _dragOffset;


    private bool _isMoving;

    private int minX, maxX, minY, maxY;

    private void Awake()
    {
    }

    private void OnMouseDown()
    {
        _dragOffset = transform.position - GetMouseWorldPosition();
    }

    private void OnMouseDrag()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;

        // Get mouse target position plus drag offset
        var mouseTarget = GetMouseWorldPosition() + _dragOffset;
        Vector3 targetPosition;
        if (_axis == MovementAxis.Horizontal)
        {
            float minX = GridGenerator.Instance.offsetX;
            float maxX = GridGenerator.Instance.offsetX + GridGenerator.Instance.gridWidth - _vehicleSize;
            if (CompareTag("Player"))
                maxX += 2;
            targetPosition = new Vector3(Mathf.Clamp(mouseTarget.x, minX, maxX), transform.position.y,
                transform.position.z);
        }
        else
        {
            float minY = GridGenerator.Instance.offsetY;
            float maxY = GridGenerator.Instance.offsetY + GridGenerator.Instance.gridHeight - _vehicleSize;
            targetPosition = new Vector3(transform.position.x, Mathf.Clamp(mouseTarget.y, minY, maxY),
                transform.position.z);
        }

        // Try to move toward the target, but stop at the first collision
        var closestAllowed = FindLastValidPosition(targetPosition);

        var origin = new Vector2(Mathf.Round(transform.position.x), Mathf.Round(transform.position.y));
        var closest = new Vector2(Mathf.Round(closestAllowed.x), Mathf.Round(closestAllowed.y));

        // If moved between horizontal / vertical blocks
        if (origin != closest)
        {
            _audioSource.Play();

            if (!_isMoving)
            {
                _isMoving = true;

                LevelManager.Instance.MoveCount += 1;
                InGameUIController.Instance.UpdateMoves(LevelManager.Instance.MoveCount);
            }
        }

        transform.position = closestAllowed;
    }

    private void OnMouseUp()
    {
        // Simple snap to the grid from the final dragged position
        transform.position = new Vector3(
            Mathf.Round(transform.position.x),
            Mathf.Round(transform.position.y),
            transform.position.z
        );

        _isMoving = false;
    }

    // Find closest non-colliding position on the path
    private Vector3 FindLastValidPosition(Vector3 targetPosition)
    {
        var currentPosition = transform.position;
        var lastAllowed = currentPosition;

        _boxCollider.enabled = false; // Ignore self-collision

        var steps = Mathf.CeilToInt(Vector3.Distance(currentPosition, targetPosition) / 0.1f); // 0.1 units per check
        for (var i = 1; i <= steps; i++)
        {
            var lerp = Vector3.Lerp(currentPosition, targetPosition, i / (float)steps);
            var hit = Physics2D.OverlapBox((Vector2)lerp + _boxCollider.offset, _boxCollider.size * 0.95f, 0f);
            if (hit != null && hit.gameObject != gameObject)
                break; // Stop before collision
            lastAllowed = lerp;
        }

        _boxCollider.enabled = true;
        return lastAllowed;
    }

    private Vector3 GetMouseWorldPosition()
    {
        var mousePoint = Input.mousePosition;
        mousePoint.z = Camera.main.transform.position.z * -1;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }
}
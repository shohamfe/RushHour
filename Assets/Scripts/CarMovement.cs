using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class CarMovement : MonoBehaviour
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

    private Vector3 _gridPosition;

    private bool _isMoving;

    private void Awake()
    {
        _gridPosition = transform.position;
    }

    private void OnMouseDown()
    {
        _dragOffset = transform.position - GetMouseWorldPosition();
    }

    private void OnMouseDrag()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;

        // 1. Calculate the desired position based on the mouse
        var targetPosition = GetMouseWorldPosition() + _dragOffset;

        // 2. Clamp the target position to the board boundaries
        if (_axis == MovementAxis.Horizontal)
        {
            float minX = GridGenerator.Instance.offsetX;
            float maxX = GridGenerator.Instance.offsetX + GridGenerator.Instance.gridWidth - _vehicleSize;

            // If this is the player car and in the exit row, allow moving out of the board to the right
            if (CompareTag("Player")) maxX += 2; // Allow to move 2 cells beyond the board edge

            targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
            targetPosition.y = transform.position.y;
        }
        else
        {
            // Vertical axis cars are limited to board bounds only
            float minY = GridGenerator.Instance.offsetY;
            float maxY = GridGenerator.Instance.offsetY + GridGenerator.Instance.gridHeight - _vehicleSize;
            targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);
            targetPosition.x = transform.position.x;
        }


        // 3. Find the last clear position on the path to the target
        var lastValidPosition = FindLastValidPosition(targetPosition);

        _isMoving = _isMoving || !transform.position.Equals(lastValidPosition);

        // 4. Play sound
        if (transform.position.Equals(lastValidPosition) && _audioSource != null)
            _audioSource.Play();

        // 5. Move the car to that last clear spot
        transform.position = lastValidPosition;
    }

    private void OnMouseUp()
    {
        // Simple snap to the grid from the final dragged position
        transform.position = new Vector3(
            Mathf.Round(transform.position.x),
            Mathf.Round(transform.position.y),
            transform.position.z
        );

        if (_isMoving)
        {
            LevelManager.Instance._moveCount += 1;
            InGameUIController.Instance.UpdateMoves(LevelManager.Instance._moveCount);
            _isMoving = false;
        }
    }

    private Vector3 FindLastValidPosition(Vector3 targetPosition)
    {
        var currentPosition = transform.position;
        var lastValidPosition = currentPosition;

        // Temporarily disable our own collider
        _boxCollider.enabled = false;

        // How many steps to check between current and target
        var steps = Mathf.RoundToInt(Vector3.Distance(currentPosition, targetPosition));

        for (var i = 1; i <= steps; i++)
        {
            var checkPosition = Vector3.MoveTowards(currentPosition, targetPosition, i);
            checkPosition = new Vector3(Mathf.Round(checkPosition.x), Mathf.Round(checkPosition.y), 0);

            var hit = Physics2D.OverlapBox((Vector2)checkPosition + _boxCollider.offset, _boxCollider.size * 0.95f, 0f);

            if (hit != null)
                // Spot is blocked, so we stop checking and break the loop
                break;

            // Spot is clear, this is our new valid destination
            lastValidPosition = checkPosition;
        }

        // Re-enable our collider
        _boxCollider.enabled = true;

        return lastValidPosition;
    }

    private Vector3 GetMouseWorldPosition()
    {
        var mousePoint = Input.mousePosition;
        mousePoint.z = Camera.main.transform.position.z * -1;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }
}
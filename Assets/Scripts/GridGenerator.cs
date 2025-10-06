using UnityEngine;

public class GridGenerator : Singleton<GridGenerator>
{
    [Header("Grid Dimensions")] [SerializeField]
    public int gridWidth = 6;

    [SerializeField] public int gridHeight = 6;

    [Header("Grid Position Offset")] [SerializeField]
    public int offsetX;

    [SerializeField] public int offsetY;


    [Header("Prefab")] [SerializeField] private GameObject logicalTilePrefab;

    private void Start()
    {
        GenerateLogicalGrid();
    }

    private void GenerateLogicalGrid()
    {
        // Check if a prefab has been assigned
        if (logicalTilePrefab == null)
        {
            Debug.LogError("Error: Logical Tile Prefab not assigned!");
            return;
        }

        // This will hold all our grid objects for easy access later
        var gridParent = new GameObject("LogicalGrid");
        gridParent.transform.parent = transform;

        // Loop through the grid dimensions
        for (var x = 0; x < gridWidth; x++)
        for (var y = 0; y < gridHeight; y++)
        {
            // Calculate the spawn position using the offset
            var spawnPosition = new Vector3(x + offsetX, y + offsetY, 0);

            // Create a new tile instance from the prefab
            var newTile = Instantiate(logicalTilePrefab, spawnPosition, Quaternion.identity);

            // Name the tile with its coordinates for easy debugging in the Hierarchy
            newTile.name = $"Tile ({x}, {y})";

            // Keep the Hierarchy clean by parenting the tiles to one object
            newTile.transform.parent = gridParent.transform;
        }
    }
}
using UnityEngine;

public class GridGenerator : Singleton<GridGenerator>
{
    [Header("Grid Dimensions")] [SerializeField]
    public int gridWidth = 6;

    [SerializeField] public int gridHeight = 6;

    [Header("Grid Position Offset")] [SerializeField]
    public int offsetX;

    [SerializeField] public int offsetY;
}
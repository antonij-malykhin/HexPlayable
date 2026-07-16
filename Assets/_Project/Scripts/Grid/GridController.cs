using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class GridController : MonoBehaviour
{
    private static readonly HexCoord[] NeighborOffsets =
    {
        new HexCoord(1, 0),
        new HexCoord(1, -1),
        new HexCoord(0, -1),
        new HexCoord(-1, 0),
        new HexCoord(-1, 1),
        new HexCoord(0, 1)
    };

    [SerializeField] private Transform gridRoot;
    [SerializeField] private GridCellView cellViewPrefab;
    [SerializeField] private float yStackOffset = 0.75f;
    [SerializeField] private float cellWidthSpacing = 3f;
    [SerializeField] private float cellHeightSpacing = 2f;
    [SerializeField] private Vector2 gridOrigin = Vector2.zero;
    [SerializeField] private VFXPlayer vfxPlayer;

    private GameConfig config;
    private readonly Dictionary<HexCoord, Cell> cellsByCoord = new Dictionary<HexCoord, Cell>();
    private readonly Dictionary<HexCoord, List<HexCoord>> neighborsByCoord = new Dictionary<HexCoord, List<HexCoord>>();
    private readonly List<HexCoord> activeCoords = new List<HexCoord>();
    private Cell hoveredCell;
    private HexGrid hexGrid;
    private IStackFactory stackFactory;

    public bool IsEmpty
    {
        get
        {
            if (activeCoords.Count == 0)
            {
                return true;
            }

            for (int i = 0; i < activeCoords.Count; i++)
            {
                Cell cell = GetCell(activeCoords[i]);
                if (cell != null && !cell.IsEmpty)
                {
                    return false;
                }
            }

            return true;
        }
    }

    public bool IsFull
    {
        get
        {
            if (activeCoords.Count == 0)
            {
                return false;
            }

            for (int i = 0; i < activeCoords.Count; i++)
            {
                Cell cell = GetCell(activeCoords[i]);
                if (cell != null && cell.IsEmpty)
                {
                    return false;
                }
            }

            return true;
        }
    }

    public void Initialize(GameConfig gameConfig, IStackFactory stackFactory)
    {
        this.stackFactory = stackFactory;
        config = gameConfig;
        hexGrid = new HexGrid(gridRoot != null ? gridRoot : transform, config.HexRadius);
        CreateCells();
    }

    private void CreateCells()
    {
        ClearCells();

        if (config == null || config.HexGridConfig == null)
        {
            return;
        }

        Transform parent = gridRoot != null ? gridRoot : transform;
        List<HexCoord> generatedCoords = HexGridGenerator.Generate(config.HexGridConfig);

        for (int i = 0; i < generatedCoords.Count; i++)
        {
            HexCoord coord = generatedCoords[i];
            Vector3 worldPosition = GetWorldPosition(coord);
            GridCellView view = null;

            if (cellViewPrefab != null)
            {
                view = Instantiate(cellViewPrefab, parent);
                view.Initialize(coord, worldPosition, parent);
                view.ConfigureHoverAnimation(
                    config.CellHoverScaleMultiplier,
                    config.CellHoverEnterDuration,
                    config.CellHoverExitDuration);
            }

            cellsByCoord[coord] = new Cell(coord, view);
            activeCoords.Add(coord);
        }

        RebuildNeighborCache();
    }

    public bool IsWithinBounds(HexCoord coord)
    {
        return cellsByCoord.ContainsKey(coord);
    }

    public Cell GetCell(HexCoord coord)
    {
        cellsByCoord.TryGetValue(coord, out Cell cell);
        return cell;
    }

    public bool IsCellFree(HexCoord coord)
    {
        Cell cell = GetCell(coord);
        return cell != null && cell.IsEmpty;
    }

    public void TrySetHoveredCell(HexCoord coord)
    {
        Cell nextCell = GetCell(coord);
        if (nextCell == null || !nextCell.IsEmpty || nextCell.View == null)
        {
            ClearHoveredCell();
            return;
        }

        if (hoveredCell == nextCell)
        {
            return;
        }

        ClearHoveredCell();
        hoveredCell = nextCell;
        hoveredCell.View.SetHoverState(true);
    }

    public void ClearHoveredCell()
    {
        if (hoveredCell == null)
        {
            return;
        }

        if (hoveredCell.View != null)
        {
            hoveredCell.View.SetHoverState(false);
        }

        hoveredCell = null;
    }

    public IEnumerable<HexCoord> GetNeighbors(HexCoord coord)
    {
        if (!neighborsByCoord.TryGetValue(coord, out List<HexCoord> neighbors))
        {
            yield break;
        }

        for (int i = 0; i < neighbors.Count; i++)
        {
            yield return neighbors[i];
        }
    }

    public Vector3 GetWorldPosition(HexCoord coord, float yOffset = 0f)
    {
        Vector3 worldPosition = hexGrid != null
            ? hexGrid.HexToWorld(coord)
            : new Vector3(coord.Q * 1.5f, 0f, coord.R * Mathf.Sqrt(3f) + coord.Q * Mathf.Sqrt(3f) * 0.5f);

        worldPosition += new Vector3(gridOrigin.x, 0f, gridOrigin.y);
        worldPosition.y = yOffset;
        return worldPosition;
    }

    public bool TryGetCoordFromWorldPosition(Vector3 worldPosition, out HexCoord coord)
    {
        coord = new HexCoord(-1, -1);
        if (activeCoords.Count == 0 || hexGrid == null)
        {
            return false;
        }

        Vector3 adjustedWorldPosition = worldPosition - new Vector3(gridOrigin.x, 0f, gridOrigin.y);
        HexCoord candidate = hexGrid.WorldToHex(adjustedWorldPosition);
        if (!IsWithinBounds(candidate))
        {
            return false;
        }

        float maxDistance = Mathf.Max(cellWidthSpacing, cellHeightSpacing) * 0.8f;
        float maxDistanceSqr = maxDistance * maxDistance;
        Vector3 candidatePosition = GetWorldPosition(candidate);
        float deltaX = worldPosition.x - candidatePosition.x;
        float deltaZ = worldPosition.z - candidatePosition.z;
        float distanceSqr = deltaX * deltaX + deltaZ * deltaZ;

        if (distanceSqr > maxDistanceSqr)
        {
            return false;
        }

        coord = candidate;
        return true;
    }

    public HexCoord GetRandomEmptyCell()
    {
        List<HexCoord> emptyCells = new List<HexCoord>();

        for (int i = 0; i < activeCoords.Count; i++)
        {
            HexCoord coord = activeCoords[i];
            Cell cell = GetCell(coord);
            if (cell != null && cell.IsEmpty)
            {
                emptyCells.Add(coord);
            }
        }

        if (emptyCells.Count == 0)
        {
            return new HexCoord(-1, -1);
        }

        return emptyCells[UnityEngine.Random.Range(0, emptyCells.Count)];
    }

    public bool CellIsReadyToAttach(StackController stack, HexCoord coord)
    {
        if (stack == null || !IsCellFree(coord))
        {
            return false;
        }

        return true;
    }

    public IEnumerator AttachStackToCell(StackController stack, HexCoord coord)
    {
        if (stack == null)
        {
            yield break;
        }

        Cell cell = GetCell(coord);
        cell.SetOccupant(stack);
        yield return stack.AttachToCell(cell, GetWorldPosition(coord, yStackOffset));
    }

    public void ClearCellFromStack(StackController stack)
    {
        if (stack == null || stack.CurrentCell == null)
        {
            return;
        }

        Cell cell = stack.CurrentCell;
        cell.ClearOccupant(stack);
    }

    public void ConsumeStack(StackController stack, int indexColorToConsume)
    {
        if (stack == null)
        {
            return;
        }

        if (stack.CurrentCell != null && !stack.CurrentCell.IsEmpty)
        {
            stack.CurrentCell.ClearOccupant(stack);
        }
        vfxPlayer.PlayConsumeEffect(stack.position, indexColorToConsume);
        stackFactory.RealizeStack(stack);
    }

    private void ClearCells()
    {
        ClearHoveredCell();

        foreach (Cell cell in cellsByCoord.Values)
        {
            if (cell != null && cell.View != null)
            {
                Destroy(cell.View.gameObject);
            }
        }

        cellsByCoord.Clear();
        neighborsByCoord.Clear();
        activeCoords.Clear();
    }

    private void RebuildNeighborCache()
    {
        neighborsByCoord.Clear();

        for (int i = 0; i < activeCoords.Count; i++)
        {
            HexCoord coord = activeCoords[i];
            List<HexCoord> neighbors = new List<HexCoord>(NeighborOffsets.Length);

            for (int j = 0; j < NeighborOffsets.Length; j++)
            {
                HexCoord neighbor = coord + NeighborOffsets[j];
                if (cellsByCoord.ContainsKey(neighbor))
                {
                    neighbors.Add(neighbor);
                }
            }

            neighborsByCoord[coord] = neighbors;
        }
    }
}

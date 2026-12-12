using System.Collections.Generic;
using UnityEngine;

namespace Voltage
{
    public class ConduitGrid : MonoBehaviour
    {
        [SerializeField] private Vector2Int gridOrigin = new Vector2Int(-16, -16);
        [SerializeField, Min(1)] private int gridWidth = 32;
        [SerializeField, Min(1)] private int gridHeight = 32;
        [SerializeField] private Vector2 fallbackCellSize = Vector2.one;
        [SerializeField] private Vector2 gridCellCenterOffset = new Vector2(-0.5f, -0.5f);
        [SerializeField] private LayerMask obstacleMask = 1 << 3;
        [SerializeField, Range(0f, 0.49f)] private float obstacleInset = 0.1f;
        [SerializeField] private bool showGridGizmos = true;
        [SerializeField] private bool debugCoordinateLogs = true;

        private Grid grid;
        private readonly Collider2D[] obstacleHits = new Collider2D[16];

        public int GridWidth => gridWidth;
        public int GridHeight => gridHeight;

        private void Awake()
        {
            EnsureGrid();
        }

        public bool TryFindPath(Vector3 startWorld, Vector3 goalWorld, List<Vector2Int> result)
        {
            EnsureGrid();

            Vector2Int start = WorldToGridCell(startWorld);
            Vector2Int goal = WorldToGridCell(goalWorld);
            LogCoordinate("SourceNode", startWorld, start);
            LogCoordinate("TargetNode", goalWorld, goal);

            if (!IsInBounds(start) || !IsInBounds(goal))
            {
                Debug.LogError(
                    $"Conduit route endpoints must be inside the {gridWidth}x{gridHeight} grid.",
                    this);
                return false;
            }

            bool foundPath = GridPathfinder.TryFindPath(
                start,
                goal,
                gridWidth,
                gridHeight,
                cell => IsBlocked(cell) && cell != start && cell != goal,
                result);

            if (debugCoordinateLogs)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    for (int x = 0; x < gridWidth; x++)
                    {
                        var cell = new Vector2Int(x, y);
                        if (IsBlocked(cell))
                        {
                            Vector3 obstacleWorld = GetBlockingColliderWorldPosition(cell);
                            LogCoordinate("Obstacle", obstacleWorld, cell);
                        }
                    }
                }

                foreach (Vector2Int cell in result)
                    LogCoordinate("Path", GetCellCenterWorld(cell), cell);
            }

            return foundPath;
        }

        public Vector3 GetCellCenterWorld(Vector2Int cell)
        {
            EnsureGrid();
            if (grid != null)
            {
                return grid.GetCellCenterWorld(
                    new Vector3Int(cell.x + gridOrigin.x, cell.y + gridOrigin.y, 0)) +
                    (Vector3)gridCellCenterOffset;
            }

            Vector2 cellSize = new Vector2(
                Mathf.Max(0.01f, fallbackCellSize.x),
                Mathf.Max(0.01f, fallbackCellSize.y));
            var localPosition = new Vector3(
                (cell.x + gridOrigin.x + 0.5f) * cellSize.x,
                (cell.y + gridOrigin.y + 0.5f) * cellSize.y,
                0f);
            return transform.TransformPoint(localPosition) + (Vector3)gridCellCenterOffset;
        }

        private void OnDrawGizmos()
        {
            if (!showGridGizmos)
                return;

            EnsureGrid();
            Vector3 cellSize = grid != null
                ? grid.cellSize
                : new Vector3(fallbackCellSize.x, fallbackCellSize.y, 1f);
            Vector3 gizmoSize = new Vector3(
                Mathf.Max(0.01f, cellSize.x * 0.9f),
                Mathf.Max(0.01f, cellSize.y * 0.9f),
                Mathf.Max(0.01f, cellSize.z * 0.9f));

            for (int y = 0; y < gridHeight; y++)
            {
                for (int x = 0; x < gridWidth; x++)
                {
                    var cell = new Vector2Int(x, y);
                    Gizmos.color = IsBlocked(cell) ? Color.red : Color.green;
                    Gizmos.DrawWireCube(GetCellCenterWorld(cell), gizmoSize);
                }
            }
        }

        private bool IsBlocked(Vector2Int cell)
        {
            Vector3 worldPosition = GetCellCenterWorld(cell);
            float sampleSize = Mathf.Max(0.01f, 1f - obstacleInset * 2f);
            int hitCount = Physics2D.OverlapBoxNonAlloc(
                worldPosition,
                new Vector2(sampleSize, sampleSize),
                0f,
                obstacleHits,
                obstacleMask);

            return hitCount == obstacleHits.Length || hitCount > 0;
        }

        private Vector3 GetBlockingColliderWorldPosition(Vector2Int cell)
        {
            Vector3 worldPosition = GetCellCenterWorld(cell);
            float sampleSize = Mathf.Max(0.01f, 1f - obstacleInset * 2f);
            int hitCount = Physics2D.OverlapBoxNonAlloc(
                worldPosition,
                new Vector2(sampleSize, sampleSize),
                0f,
                obstacleHits,
                obstacleMask);

            return hitCount > 0
                ? obstacleHits[0].bounds.center
                : worldPosition;
        }

        private Vector2Int WorldToGridCell(Vector3 worldPosition)
        {
            if (grid != null)
            {
                Vector3Int cell = grid.WorldToCell(worldPosition - (Vector3)gridCellCenterOffset);
                return new Vector2Int(cell.x - gridOrigin.x, cell.y - gridOrigin.y);
            }

            Vector3 localPosition = transform.InverseTransformPoint(worldPosition);
            Vector2 cellSize = new Vector2(
                Mathf.Max(0.01f, fallbackCellSize.x),
                Mathf.Max(0.01f, fallbackCellSize.y));
            return new Vector2Int(
                Mathf.FloorToInt(localPosition.x / cellSize.x) - gridOrigin.x,
                Mathf.FloorToInt(localPosition.y / cellSize.y) - gridOrigin.y);
        }

        private bool IsInBounds(Vector2Int cell)
        {
            return cell.x >= 0 && cell.y >= 0 && cell.x < gridWidth && cell.y < gridHeight;
        }

        private void LogCoordinate(string label, Vector3 worldPosition, Vector2Int gridCell)
        {
            if (!debugCoordinateLogs)
                return;

            Vector3 reconstructedWorld = GetCellCenterWorld(gridCell);
            Debug.Log(
                $"{label}: world=({worldPosition.x:F2}, {worldPosition.y:F2}, {worldPosition.z:F2}), " +
                $"grid=({gridCell.x}, {gridCell.y}), " +
                $"reconstructed=({reconstructedWorld.x:F2}, {reconstructedWorld.y:F2}, " +
                $"{reconstructedWorld.z:F2})",
                this);
        }

        private void EnsureGrid()
        {
            if (grid == null)
                grid = GetComponent<Grid>();
        }
    }
}

using System.Collections;
using UnityEngine;

public sealed class InputController : MonoBehaviour
{
    [SerializeField] private Camera worldCamera;
    [SerializeField] private float trayPickRadiusPixels = 120f;
    [SerializeField] private Vector3 yOffsetForStack = new Vector3(0f, 1f, 0f);

    private GameManager gameManager;
    private StackController activeStack;
    private bool isDragging;
    private static Ray cameraRay;
    private static Plane boardPlane;
    private Vector3 intersectionBoardPoint;
    private Vector3 dragPositionOnBoard;

    public void Initialize(GameManager manager)
    {
        gameManager = manager;
    }

    private void Start()
    {
        // Создаем математическую плоскость, где лежит наша доска (например, Y = 0)
        boardPlane = new Plane(Vector3.up, Vector3.zero);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            bool startedDragging = BeginDragFromScreen(Input.mousePosition);
            if (startedDragging)
            {
                gameManager?.TutorialManager?.NotifyStackPickedFromTray();
            }
        }

        if (isDragging && activeStack != null && Input.GetMouseButton(0))
        {
            dragPositionOnBoard = RaycastToBoardPlane(Input.mousePosition);
            activeStack.DragTo(dragPositionOnBoard + yOffsetForStack);
            UpdateHoveredCell(dragPositionOnBoard);
        }

        if (isDragging && activeStack != null && Input.GetMouseButtonUp(0))
        {
            StartCoroutine(EndDragFromScreen(Input.mousePosition));
        }
    }

    private bool BeginDragFromScreen(Vector3 screenPosition)
    {
        if (isDragging)
        {
            return false;
        }

        if (gameManager == null || gameManager.TrayController == null)
        {
            return false;
        }

        Camera camera = worldCamera != null ? worldCamera : Camera.main;
        activeStack = gameManager.TrayController.TryGetStackFromScreenPosition(screenPosition, camera, trayPickRadiusPixels);
        if (activeStack == null)
        {
            return false;
        }

        dragPositionOnBoard = RaycastToBoardPlane(Input.mousePosition);
        activeStack.BeginDrag(dragPositionOnBoard + yOffsetForStack);
        gameManager.GridController.ClearHoveredCell();
        UpdateHoveredCell(dragPositionOnBoard);
        isDragging = true;
        return true;
    }

    private IEnumerator EndDragFromScreen(Vector3 screenPosition)
    {
        if (activeStack == null)
        {
            gameManager?.GridController?.ClearHoveredCell();
            yield break;
        }

        StackController draggedStack = activeStack;
        // Получаем луч из камеры в точку на экране
        intersectionBoardPoint = RaycastToBoardPlane(screenPosition);

        bool cellIsReady = CellIsReadyToAttach(draggedStack, intersectionBoardPoint);

        isDragging = false;
        gameManager?.GridController?.ClearHoveredCell();

        draggedStack.EndDrag(cellIsReady);
        gameManager?.TutorialManager?.NotifyPlacementAttemptResult(cellIsReady);

        if (cellIsReady)
        {
            yield return StartCoroutine(gameManager?.GridController?.AttachStackToCell(draggedStack, gameManager!.LastCellReadyForAttach));
            gameManager?.OnStackPlaced(draggedStack);
        } else
        {
            //draggedStack.ReturnToHome();
        }

        activeStack = null;
    }

    private void OnDisable()
    {
        gameManager?.GridController?.ClearHoveredCell();
    }

    private static Vector3 RaycastToBoardPlane(Vector3 screenPosition)
    {
        cameraRay = Camera.main.ScreenPointToRay(screenPosition);
        Vector3 intersectionPoint = Vector3.zero;
        // Находим точку пересечения луча с плоскостью доски
        if (boardPlane.Raycast(cameraRay, out float distance))
        {
            intersectionPoint = cameraRay.GetPoint(distance);
            // intersectionPoint — это точные мировые координаты (X, Z) над доской
        }

        return intersectionPoint;
    }

    private bool CellIsReadyToAttach(StackController stack, Vector3 worldPosition)
    {
        if (gameManager == null || gameManager.GridController == null || stack == null)
        {
            return false;
        }

        if (!gameManager.GridController.TryGetCoordFromWorldPosition(worldPosition, out HexCoord coord))
        {
            return false;
        }

        bool cellIsReady = gameManager.GridController.CellIsReadyToAttach(stack, coord);
        if (cellIsReady)
        {
            gameManager.RegisterPlacement(coord);
        }

        return cellIsReady;
    }

    private void UpdateHoveredCell(Vector3 worldPosition)
    {
        if (gameManager == null || gameManager.GridController == null)
        {
            return;
        }

        if (!gameManager.GridController.TryGetCoordFromWorldPosition(worldPosition, out HexCoord coord))
        {
            gameManager.GridController.ClearHoveredCell();
            return;
        }

        if (!gameManager.GridController.IsCellFree(coord))
        {
            gameManager.GridController.ClearHoveredCell();
            return;
        }

        gameManager.GridController.TrySetHoveredCell(coord);
    }

    private Vector3 ScreenToWorld(Vector2 screenPosition)
    {
        Camera camera = worldCamera != null ? worldCamera : Camera.main;
        if (camera == null)
        {
            return screenPosition;
        }

        Vector3 point = new Vector3(screenPosition.x, screenPosition.y, camera.nearClipPlane);
        return camera.ScreenToWorldPoint(point);
    }

    private void OnDrawGizmos()
    {
        if (isDragging && activeStack != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(intersectionBoardPoint, 0.5f);
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(dragPositionOnBoard, 0.5f);
        }
    }
}

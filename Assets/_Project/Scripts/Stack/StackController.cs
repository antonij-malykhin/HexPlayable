using System;
using System.Collections;
using UnityEngine;

public class StackController
{
    private Stack stackModel;
    private StackView stackView;
    private GameConfig config;
    private Cell currentCell;
    private Vector3 homePosition;
    private bool isDragging;
    private bool waitingForDragStartAnimation;
    public int TopColorIndex => stackModel?.TopColorIndex ?? -1;
    public Cell CurrentCell => currentCell;
    public int Count => stackModel?.Count ?? 0;
    public bool IsDragging => isDragging;
    public int TraySlotIndex { get; private set; } = -1;
    public Stack StackData => stackModel;

    public Vector3 position => stackView != null ? stackView.transform.position : Vector3.zero;

    public StackController(Stack stackModel, StackView stackView, GameConfig gameConfig)
    {
        config = gameConfig;
        this.stackModel = stackModel;
        this.stackView = stackView;
    }

    public void BeginDrag(Vector3 pointerWorldPosition)
    {
        if (isDragging)
        {
            return;
        }

        isDragging = true;
        waitingForDragStartAnimation = true;
        stackView.StartCoroutine(stackView.AnimateMoveTo(pointerWorldPosition, config != null ? config.DragMoveDuration : 0.05f, OnBeginDragMoveCompleted));
        SetDraggingVisual(true);
        stackView.transform.localScale = Vector3.one * (config != null ? config.DragScale : 1.1f);
    }

    public void DragTo(Vector3 pointerWorldPosition)
    {
        if (!IsReadyForDirectDragMove())
        {
            return;
        }

        stackView.transform.position = pointerWorldPosition;
    }

    public void EndDrag(bool placedSuccessfully)
    {
        isDragging = false;
        waitingForDragStartAnimation = false;
        SetDraggingVisual(false);
        stackView.transform.localScale = Vector3.one;

        if (!placedSuccessfully)
        {
            ReturnToHome();
        }
    }

    public IEnumerator AttachToCell(Cell cell, Vector3 worldPosition)
    {
        currentCell = cell;
        homePosition = worldPosition;
        stackView.transform.SetParent(cell.View.transform, true);
        yield return stackView.AnimateMoveTo(worldPosition, config != null ? config.SnapBackDuration : 0.25f);
    }

    public void AttachToTraySlot(int slotIndex, Vector3 worldPosition)
    {
        currentCell = null;
        TraySlotIndex = slotIndex;
        homePosition = worldPosition;
        stackView.transform.position = worldPosition;
    }

    public void ReturnToHome()
    {
        stackView.StartCoroutine(stackView.AnimateMoveTo(homePosition, config != null ? config.SnapBackDuration : 0.25f));
    }

    public bool TryPopTopItem(out StackItem item, out StackItemView itemView, out Vector3 worldStartPosition, Transform transferParent)
    {
        item = null;
        itemView = null;
        worldStartPosition = position;

        if (stackModel == null || stackModel.Count == 0 || stackView == null)
        {
            return false;
        }

        int topIndex = stackModel.Count - 1;
        worldStartPosition = stackView.GetItemWorldPosition(topIndex);

        bool hasView = stackView.TryTakeTopItemView(transferParent, out itemView);
        if (!hasView)
        {
            return false;
        }

        item = stackModel.RemoveItem();
        if (item == null)
        {
            stackView.AddTransferredItemView(itemView);
            itemView = null;
            return false;
        }

        return true;
    }

    public void PushItemWithView(StackItem item, StackItemView itemView)
    {
        if (item == null || itemView == null || stackModel == null || stackView == null)
        {
            return;
        }

        stackModel.AddItem(item);
        stackView.AddTransferredItemView(itemView);
    }

    public Vector3 GetItemWorldPositionByIndex(int itemIndex)
    {
        if (stackView == null)
        {
            return position;
        }

        return stackView.GetItemWorldPosition(itemIndex);
    }

    public int CountTopItemsWithColor(int colorIndex)
    {
        return stackModel != null ? stackModel.CountTopItemsWithColor(colorIndex) : 0;
    }

    private void SetDraggingVisual(bool dragged)
    {
        stackView.SetDraggingVisual(dragged);
    }

    private bool IsReadyForDirectDragMove()
    {
        return isDragging && !waitingForDragStartAnimation;
    }

    private void OnBeginDragMoveCompleted()
    {
        waitingForDragStartAnimation = false;
    }

    public bool AllElementsSameColor()
    {
        if (stackModel == null || stackModel.Count == 0)
        {
            return false;
        }

        int firstColor = stackModel.ColorIndex(0);
        for (int i = 1; i < stackModel.Count; i++)
        {
            if (stackModel.ColorIndex(i) != firstColor)
            {
                return false;
            }
        }

        return true;
    }

    public StackItemView[] GetItemViews()
    {
        return stackView.GetItemViews();
    }

    public StackView GetStackView()
    {
        return stackView;
    }

    public void Clear()
    {
        stackModel.Clear();
        stackView.Clear();
    }
}

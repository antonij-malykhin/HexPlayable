using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MergeResolver : MonoBehaviour
{
    private float consumeItemDuration;
    private float consumeItemDelay;
    private float transferArcHeight;
    private IMergeAnimator mergeAnimator;
    private GameManager gameManager;
    private GridController gridController;

    internal struct StackNode
    {
        public HexCoord Coord;
        public StackController Stack;

        public StackNode(HexCoord coord, StackController stack)
        {
            Coord = coord;
            Stack = stack;
        }
    }

    public void Initialize(GameManager manager, GridController gridController, GameConfig config)
    {
        consumeItemDuration = config != null ? config.ConsumeItemDuration : 0.1f;
        consumeItemDelay = config != null ? config.ConsumeItemDelay : 0.03f;
        transferArcHeight = config != null ? config.TransferArcHeight : 0.5f;
        gameManager = manager;
        this.gridController = gridController;

        mergeAnimator = new CoroutineMergeAnimator(this, transferArcHeight);
    }

    public void ResolveCurrentPlacement(HexCoord placedCoord)
    {
        Cell placedCell = gridController.GetCell(placedCoord);
        if (placedCell == null || placedCell.IsEmpty)
        {
            return;
        }

        StackController targetStack = placedCell.Occupant;
        if (targetStack == null || targetStack.Count == 0)
        {
            return;
        }

        List<StackNode> neighbors = new List<StackNode>();

        foreach (HexCoord neighborCoord in gridController.GetNeighbors(placedCoord))
        {
            Cell neighborCell = gridController.GetCell(neighborCoord);
            if (neighborCell == null || neighborCell.IsEmpty)
            {
                continue;
            }

            StackController neighborStack = neighborCell.Occupant;
            if (neighborStack == null || neighborStack.Count == 0)
            {
                continue;
            }

            neighbors.Add(new StackNode(neighborCoord, neighborStack));
        }

        //Win
        if (neighbors.Count == 0)
        {
            if (gridController.IsEmpty)
            {
                gameManager.ShowEndCard();
            }
            return;
        }

        gameManager.StartCoroutine(MergeGroup(targetStack, neighbors));
    }

    internal IEnumerator MergeGroup(StackController targetStack, List<StackNode> neighborNodes)
    {
        if (targetStack == null || neighborNodes == null || neighborNodes.Count == 0)
        {
            yield break;
        }

        neighborNodes.Sort((left, right) =>
        {
            int qCompare = left.Coord.Q.CompareTo(right.Coord.Q);
            return qCompare != 0 ? qCompare : left.Coord.R.CompareTo(right.Coord.R);
        });

        int mergeIndex = 0;
        bool movedInPass;
        int passCount = 0;
        int maxPasses = 64;

        do
        {
            movedInPass = false;
            passCount++;

            for (int i = 0; i < neighborNodes.Count; i++)
            {
                StackController sourceStack = neighborNodes[i].Stack;
                if (sourceStack == null || sourceStack.Count == 0 || targetStack.Count == 0)
                {
                    continue;
                }

                int colorToMove = targetStack.TopColorIndex;
                if (colorToMove < 0 || sourceStack.TopColorIndex != colorToMove)
                {
                    continue;
                }

                float duration = gameManager != null && gameManager.Config != null
                    ? gameManager.Config.MergeBaseDuration / Mathf.Pow(gameManager.Config.MergeSpeedMultiplier, mergeIndex)
                    : 0.3f;

                int sourceCountBefore = sourceStack.Count;
                yield return TransferStackItems(sourceStack, targetStack, colorToMove, duration);
                if (sourceStack.Count < sourceCountBefore)
                {
                    movedInPass = true;
                }

                mergeIndex++;
            }

            for (int i = 0; i < neighborNodes.Count; i++)
            {
                for (int j = i + 1; j < neighborNodes.Count; j++)
                {
                    StackNode receiverNode = neighborNodes[i];
                    StackNode sourceNode = neighborNodes[j];

                    if (!AreAdjacent(receiverNode.Coord, sourceNode.Coord))
                    {
                        continue;
                    }

                    StackController receiver = receiverNode.Stack;
                    StackController source = sourceNode.Stack;

                    if (receiver == null || source == null || receiver.Count == 0 || source.Count == 0)
                    {
                        continue;
                    }

                    int colorToMove = receiver.TopColorIndex;
                    if (colorToMove < 0 || source.TopColorIndex != colorToMove)
                    {
                        continue;
                    }

                    float duration = gameManager != null && gameManager.Config != null
                        ? gameManager.Config.MergeBaseDuration / Mathf.Pow(gameManager.Config.MergeSpeedMultiplier, mergeIndex)
                        : 0.3f;

                    int sourceCountBefore = source.Count;
                    yield return TransferStackItems(source, receiver, colorToMove, duration);
                    if (source.Count < sourceCountBefore)
                    {
                        movedInPass = true;
                    }

                    mergeIndex++;
                }
            }
        }

        while (movedInPass && passCount < maxPasses);

        if (targetStack.Count >= gameManager.Config.DestructionThreshold && targetStack.AllElementsSameColor())
        {
            yield return ConsumeStack(targetStack);
        }
        
        foreach (StackNode node in neighborNodes)
        {
            if (node.Stack.Count >= gameManager.Config.DestructionThreshold && node.Stack.AllElementsSameColor())
            {
                yield return ConsumeStack(node.Stack);
            }
        }

        if (gameManager != null)
        {
            if (gridController != null && gridController.IsEmpty)
            {
                //Win
                gameManager.ShowEndCard(GameManager.LevelResult.Complete);
            }

            if (gridController != null && gridController.IsFull)
            {
                //Lose
                gameManager.ShowEndCard(GameManager.LevelResult.Failed);
            }
        }
    }

    private bool AreAdjacent(HexCoord left, HexCoord right)
    {
        foreach (HexCoord neighbor in gridController.GetNeighbors(left))
        {
            if (neighbor.Equals(right))
            {
                return true;
            }
        }

        return false;
    }

    private IEnumerator TransferStackItems(StackController fromStack, StackController toStack, int colorToMove, float stackTransferDuration)
    {
        int itemsToMove = fromStack.CountTopItemsWithColor(colorToMove);
        if (itemsToMove <= 0)
        {
            yield break;
        }

        float itemDuration = Mathf.Max(0.04f, stackTransferDuration);
        float launchDelay = Mathf.Min(0.05f, itemDuration * 0.35f); // стартуем следующий раньше завершения предыдущего

        int launched = 0;
        int completed = 0;

        int reservedTargetIndex = toStack.Count;

        while (launched < itemsToMove && fromStack.Count > 0 && fromStack.TopColorIndex == colorToMove)
        {
            bool popped = fromStack.TryPopTopItem(out StackItem movedItem, out StackItemView movedView, out Vector3 startPosition, transform);
            if (!popped)
            {
                break;
            }

            Vector3 targetPosition = toStack.GetItemWorldPositionByIndex(reservedTargetIndex);
            reservedTargetIndex++;

            StartCoroutine(TransferSingleItem(toStack, movedItem, movedView, startPosition, targetPosition, itemDuration, () =>
            {
                completed++;
            }));

            launched++;

            if (launchDelay > 0f)
            {
                yield return new WaitForSeconds(launchDelay);
            }
            else
            {
                yield return null;
            }
        }

        while (completed < launched)
        {
            yield return null;
        }

        if (fromStack.Count == 0 && gridController != null)
        {
            gridController.ClearCellFromStack(fromStack);
        }
    }

    private IEnumerator ConsumeStack(StackController targetStack)
    {
        float itemDuration = Mathf.Max(0.01f, consumeItemDuration);
        float itemDelay = Mathf.Max(0f, consumeItemDelay);
        int indexColorToConsume = targetStack.StackData.TopColorIndex;

        while (targetStack.Count > 0)
        {
            //TODO - Педелать способ получения элементов стака без их удаления, чтобы возвращать их в пулл
            bool popped = targetStack.TryPopTopItem(out StackItem _, out StackItemView consumedView, out Vector3 _, transform);
            if (!popped)
            {
                throw new Exception("Failed to pop item from stack during consumption. Stack may be empty or in an invalid state.");
            }

            if (consumedView != null)
            {
                mergeAnimator.AnimateItemShrink(consumedView.transform, itemDuration);
            }

            if (itemDelay > 0f)
            {
                yield return new WaitForSeconds(itemDelay);
            }
        }

        gridController.ConsumeStack(targetStack, indexColorToConsume);
    }

    private IEnumerator TransferSingleItem(
        StackController toStack,
        StackItem movedItem,
        StackItemView movedView,
        Vector3 startPosition,
        Vector3 targetPosition,
        float itemDuration,
        System.Action onComplete)
    {
        if (movedView != null)
        {
            yield return mergeAnimator.AnimateItemTransfer(movedView.transform, startPosition, targetPosition, itemDuration);
        }

        toStack.PushItemWithView(movedItem, movedView);
        onComplete?.Invoke();
    }
}

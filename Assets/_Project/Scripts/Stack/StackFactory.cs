using UnityEngine;

public class StackFactory : IStackFactory
{
    private GameConfig config;
    private StackItemView[] stackItemViewPrefabs;
    private StackView stackViewPrefab;
    private TrayView trayView;
    private StackPool stackPool;

    public StackFactory(StackPool stackPool, GameConfig gameConfig, StackItemView[] itemViewPrefabs, StackView stackViewPrefab, TrayView tray)
    {
        this.stackPool = stackPool;
        config = gameConfig;
        stackItemViewPrefabs = itemViewPrefabs;
        this.stackViewPrefab = stackViewPrefab;
        trayView = tray;
    }

    public StackController CreateStackForSlot(int slotIndex)
    {
        Vector3 slotPosition = trayView.GetSlotPosition(slotIndex);
        Transform slotParent = trayView.GetSlotAnchor(slotIndex);

        StackView stackView;
        if (stackPool.HasStackViewInPool())
        {
            stackView = stackPool.GetStackViewFromPool();
            stackView.transform.SetParent(slotParent, false);
        } else
        {
            stackView = Object.Instantiate(stackViewPrefab, slotParent, false);
        }

        //Stack stackModel = SetRandomizedState(stackView);
        Stack stackModel = SetTwoColorState(stackView);
        StackController stack = new StackController(
            stackModel,
            stackView,
            config
            );
            
        stack.AttachToTraySlot(slotIndex, slotPosition);
        
        return stack;
    }


    public void RealizeStack(StackController stack)
    {
        stackPool.ReturnStack(stack);
    }

    private Stack SetTwoColorState(StackView stackView)
    {
        int randomCount = config.GetRandomStackCount();
        int firstColorIndex = config.GetRandomColorIndex();
        int secondColorIndex = config.GetRandomColorIndex();
        int[] colorIndexes = new int[randomCount];
        for (int i = 0; i < colorIndexes.Length; i++)
        {
            colorIndexes[i] = i < randomCount / 2 ? firstColorIndex : secondColorIndex;
        }

        StackItemView[] itemViews = CreateItemViewsByColorIndexes(colorIndexes, stackItemViewPrefabs);
        Stack stackModel = new Stack(colorIndexes, randomCount);
        stackView.SetupItemsView(itemViews);
        return stackModel;
    }

    private Stack SetRandomizedState(StackView stackView)
    {
        int randomCount = config.GetRandomStackCount();
        int[] colorIndexes = new int[randomCount];
        for (int i = 0; i < colorIndexes.Length; i++)
        {
            colorIndexes[i] = config.GetRandomColorIndex();
        }

        StackItemView[] itemViews = CreateItemViewsByColorIndexes(colorIndexes, stackItemViewPrefabs);
        Stack stackModel = new Stack(colorIndexes, randomCount);
        stackView.SetupItemsView(itemViews);
        return stackModel;
    }

    private StackItemView[] CreateItemViewsByTwoColorIndexes(int firstColor, int secondColor, int randomCount, StackItemView[] stackItemViewPrefabs)
    {
        if (stackItemViewPrefabs == null || stackItemViewPrefabs.Length == 0)
        {
            throw new System.ArgumentException("Stack item view prefabs cannot be null or empty.");
        }

        StackItemView[] itemViews = new StackItemView[randomCount];
        for (int i = 0; i < randomCount; i++)
        {
            if (i < randomCount / 2)
            {
                if (stackPool.HasItemViewInPool(firstColor))
                {
                    itemViews[i] = stackPool.GetItemViewFromPool(firstColor);
                    continue;
                }
                else
                {
                    StackItemView prefab = stackItemViewPrefabs[firstColor];
                    itemViews[i] = Object.Instantiate(prefab);
                    itemViews[i].ColorIndex = firstColor;
                }
            }
            else
            {
                if (stackPool.HasItemViewInPool(secondColor))
                {
                    itemViews[i] = stackPool.GetItemViewFromPool(secondColor);
                    continue;
                }
                else
                {
                    StackItemView prefab = stackItemViewPrefabs[secondColor];
                    itemViews[i] = Object.Instantiate(prefab);
                    itemViews[i].ColorIndex = secondColor;
                }
            }
        }

        return itemViews;
    }

    private StackItemView[] CreateItemViewsByColorIndexes(int[] colorIndexes, StackItemView[] stackItemViewPrefabs)
    {
        if (colorIndexes == null || colorIndexes.Length == 0 || stackItemViewPrefabs == null || stackItemViewPrefabs.Length == 0)
        {
            return new StackItemView[0];
        }

        StackItemView[] itemViews = new StackItemView[colorIndexes.Length];
        for (int i = 0; i < colorIndexes.Length; i++)
        {
            int colorIndex = colorIndexes[i];
            if (stackPool.HasItemViewInPool(colorIndex))
            {
                itemViews[i] = stackPool.GetItemViewFromPool(colorIndex);
                continue;
            } else
            {
                StackItemView prefab = stackItemViewPrefabs[colorIndex];
                itemViews[i] = Object.Instantiate(prefab);
                itemViews[i].ColorIndex = colorIndex;
            }
        }

        return itemViews;
    }
}

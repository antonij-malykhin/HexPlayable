using System.Collections.Generic;
using UnityEngine;

public class StackPool
{
    private readonly List<StackItemView> stackItemViewPool = new List<StackItemView>();
    private readonly List<StackView> stackViewsPool = new List<StackView>();
    private Transform poolRoot;

    public StackPool(Transform poolRoot)
    {
        this.poolRoot = poolRoot;
    }
    public void ReturnStack(StackController stack)
    {
        StackItemView[] itemViews = stack.GetItemViews();
        StackView stackView = stack.GetStackView();
        stackItemViewPool.AddRange(itemViews);
        stackViewsPool.Add(stackView);
        foreach (StackItemView itemView in itemViews)
        {
            itemView.gameObject.SetActive(false);
            itemView.transform.SetParent(poolRoot, false);
        }
        stackView.gameObject.SetActive(false);
        stackView.transform.SetParent(poolRoot, false);
        stack.Clear();
    }

    public  StackItemView GetItemViewFromPool(int colorIndex)
    {
        for (int i = 0; i < stackItemViewPool.Count; i++)
        {
            StackItemView itemView = stackItemViewPool[i];
            if (itemView != null && itemView.ColorIndex == colorIndex)
            {
                stackItemViewPool.RemoveAt(i);
                return itemView;
            }
        }

        return null;
    }

    public StackView GetStackViewFromPool()
    {
        if (stackViewsPool.Count > 0)
        {
            StackView stackView = stackViewsPool[0];
            stackViewsPool.RemoveAt(0);
            stackView.gameObject.SetActive(true);
            return stackView;
        }
        return null;
    }

    public bool HasItemViewInPool(int colorIndex)
    {
        return false;
        for (int i = 0; i < stackItemViewPool.Count; i++)
        {
            StackItemView itemView = stackItemViewPool[i];
            if (itemView != null && itemView.ColorIndex == colorIndex)
            {
                return true;
            }
        }

        return false;
    }

    public bool HasStackViewInPool()
    {
        return false;
        return stackViewsPool.Count > 0;
    }
}
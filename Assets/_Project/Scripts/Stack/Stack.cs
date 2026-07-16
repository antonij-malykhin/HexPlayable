using System.Collections.Generic;

public class Stack
{
    private readonly List<StackItem> items = new List<StackItem>();

    public int Count => items.Count;
    public int TopColorIndex => items.Count > 0 ? items[items.Count - 1].ColorIndex : -1;
    public int ColorIndex(int itemIndex) => items.Count > 0 ? items[itemIndex % items.Count].ColorIndex : -1;

    public Stack(int[] initialColorIndexs, int initialCount)
    {
        AddItems(initialColorIndexs, initialCount);
    }

    public void AddItem(StackItem item)
    {
        if (item != null)
        {
            items.Add(item);
        }
    }

    public void AddItems(int[] colorIndexes, int count)
    {
        for (int i = 0; i < count; i++)
        {
            int colorIndex = colorIndexes[i % colorIndexes.Length];
            items.Add(new StackItem(colorIndex));
        }
    }

    public StackItem RemoveItem()
    {
        if (items.Count == 0)
        {
            return null;
        }

        int lastIndex = items.Count - 1;
        StackItem item = items[lastIndex];
        items.RemoveAt(lastIndex);
        return item;
    }

    public int CountTopItemsWithColor(int colorIndex)
    {
        if (items.Count == 0)
        {
            return 0;
        }

        int count = 0;
        for (int i = items.Count - 1; i >= 0; i--)
        {
            if (items[i].ColorIndex != colorIndex)
            {
                break;
            }

            count++;
        }

        return count;
    }

    public void Clear()
    {
        items.Clear();
    }
}

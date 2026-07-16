public class StackItem
{
    public int ColorIndex { get; private set; }

    public StackItem(int colorIndex)
    {
        ColorIndex = colorIndex;
    }

    public void SetColorIndex(int colorIndex)
    {
        ColorIndex = colorIndex;
    }
}

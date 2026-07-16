public interface IStackFactory
{
    public StackController CreateStackForSlot(int slotIndex);
    public void RealizeStack(StackController stack);
}

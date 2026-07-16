using System;

[Serializable]
public class Cell
{
    public HexCoord Coord { get; }
    public StackController Occupant { get; private set; }
    public GridCellView View { get; }

    public bool IsEmpty => Occupant == null;

    public Cell(HexCoord coord, GridCellView view = null)
    {
        Coord = coord;
        View = view;
    }

    public void SetOccupant(StackController stack)
    {
        Occupant = stack;
    }

    public void ClearOccupant(StackController stack)
    {
        if (Occupant == stack)
        {
            Occupant = null;
        }
    }
}

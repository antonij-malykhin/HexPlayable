using UnityEngine;

[CreateAssetMenu(menuName = "Hex/Grid Config")]
public class HexGridConfig : ScriptableObject
{
    [Header("Размер гекса (центр -> вершина)")]
    public float HexRadius = 0.5f;

    [Header("Размер прямоугольной области генерации")]
    public int MaxQ = 3;
    public int MaxR = 3;

    [Header("Дополнительный фильтр")]
    public bool UseHexShape = true;

    [Header("Радиус игрового поля")]
    public int HexShapeRadius = 3;
}

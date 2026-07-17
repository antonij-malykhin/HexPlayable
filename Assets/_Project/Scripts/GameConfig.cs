using UnityEngine;

[CreateAssetMenu(menuName = "HexaMerge/Game Config", fileName = "GameConfig")]
public class GameConfig : ScriptableObject
{
    [Header("General Settings")]
    [SerializeField] private HexGridConfig hexGridConfig;
    [SerializeField] private float levelDurationSeconds = 60f;
    [Header("Stack Settings")]
    [SerializeField] private int minStackCount = 1;
    [SerializeField] private int maxStackCount = 5;
    [SerializeField] private int destructionThreshold = 10;
    [SerializeField] private int colorsCount = 7;
    [SerializeField] private float instantiateStackDuration = 0.3f;
    [Header("Animation Settings")]
    [Header("Animation Drag and Drop")]

    [SerializeField] private float dragScale = 1.1f;
    [SerializeField] private float dragMoveDuration = 0.1f;
    [SerializeField] private float snapBackDuration = 0.25f;
    [SerializeField] private float cellHoverScaleMultiplier = 3f;
    [SerializeField] private float cellHoverEnterDuration = 0.12f;
    [SerializeField] private float cellHoverExitDuration = 0.1f;

    [Header("Animation Merge and Destruction")]
    [SerializeField] private float mergeBaseDuration = 0.3f;
    [SerializeField] private float mergeSpeedMultiplier = 1.3f;
    [SerializeField] private float consumeItemDuration = 0.1f;
    [SerializeField] private float consumeItemDelay = 0.03f;
    [SerializeField] private float transferArcHeight = 0.5f;

    [Header("Prefabs")]
    [SerializeField] private StackItemView[] stackItemViewPrefabs;
    [SerializeField] private StackView stackViewPrefab;

    public HexGridConfig HexGridConfig => hexGridConfig;
    public float HexRadius => hexGridConfig != null ? hexGridConfig.HexRadius : 1f;
    public float DragScale => dragScale;
    public float SnapBackDuration => Mathf.Max(0.01f, snapBackDuration);
    public float CellHoverScaleMultiplier => Mathf.Max(1f, cellHoverScaleMultiplier);
    public float CellHoverEnterDuration => Mathf.Max(0.01f, cellHoverEnterDuration);
    public float CellHoverExitDuration => Mathf.Max(0.01f, cellHoverExitDuration);
    public float MergeBaseDuration => Mathf.Max(0.01f, mergeBaseDuration);
    public float MergeSpeedMultiplier => Mathf.Max(1.01f, mergeSpeedMultiplier);
    public int MinStackCount => Mathf.Max(1, minStackCount);
    public int MaxStackCount => Mathf.Max(MinStackCount, maxStackCount);
    public int DestructionThreshold => Mathf.Max(1, destructionThreshold);
    public float DragMoveDuration => dragMoveDuration;
    public float LevelDurationSeconds => Mathf.Max(1f, levelDurationSeconds);
    public StackItemView[] StackItemViewPrefabs { get => stackItemViewPrefabs; }
    public StackView StackViewPrefab { get => stackViewPrefab; }
    public float ConsumeItemDuration { get => consumeItemDuration; }
    public float ConsumeItemDelay { get => consumeItemDelay; }
    public float TransferArcHeight { get => transferArcHeight; }
    public int ColorsCount { get => colorsCount; }
    public float InstantiateStackDuration { get => instantiateStackDuration; }

    public int GetRandomStackCount()
    {
        return Random.Range(MinStackCount, MaxStackCount + 1);
    }

    public int GetRandomColorIndex()
    {
        if (colorsCount <= 0)
        {
            return 0;
        }

        return Random.Range(0, colorsCount);
    }
}

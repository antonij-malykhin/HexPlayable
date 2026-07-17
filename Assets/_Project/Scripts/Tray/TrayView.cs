using UnityEngine;

public sealed class TrayView : MonoBehaviour
{
    [SerializeField] private Transform trayRoot;
    [SerializeField] private Transform[] slotAnchors = new Transform[3];
    [SerializeField] private float slotSpacing = 1.35f;

    public int SlotCount => 3;
    public Transform[] SlotAnchors => slotAnchors;

    private void Awake()
    {
        if (trayRoot == null)
        {
            trayRoot = transform;
        }
    }

    public Vector3 GetSlotPosition(int slotIndex)
    {
        Transform anchor = GetSlotAnchor(slotIndex);
        if (anchor != null)
        {
            return anchor.position;
        }

        int centeredIndex = Mathf.Clamp(slotIndex, 0, SlotCount - 1) - 1;
        return (trayRoot != null ? trayRoot : transform).position + new Vector3(centeredIndex * slotSpacing, 0f, 0f);
    }

    public Transform GetSlotAnchor(int slotIndex)
    {
        if (slotAnchors == null || slotIndex < 0 || slotIndex >= slotAnchors.Length)
        {
            return trayRoot != null ? trayRoot : transform;
        }

        return slotAnchors[slotIndex] != null ? slotAnchors[slotIndex] : (trayRoot != null ? trayRoot : transform);
    }
}
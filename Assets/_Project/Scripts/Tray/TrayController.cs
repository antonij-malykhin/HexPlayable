using System.Collections.Generic;
using UnityEngine;

public sealed class TrayController : MonoBehaviour
{
    [SerializeField] private TrayView trayView;
    
    private List<StackController> trayStacks;
    private int activeSlotIndex = -1;
    private IStackFactory stackFactory;
    private TrayAnimator trayAnimator;

    public TrayView TrayView { get => trayView; }
    public StackController ActiveStack
    {
        get
        {
            if (trayStacks == null || activeSlotIndex < 0 || activeSlotIndex >= trayStacks.Count)
            {
                return null;
            }

            return trayStacks[activeSlotIndex];
        }
    }


    public void Initialize(IStackFactory stackFactory, GameConfig config)
    {
        this.stackFactory = stackFactory;
        trayAnimator = new TrayAnimator(config.InstantiateStackDuration);

        if (config.StackItemViewPrefabs.Length == 0 || config.StackItemViewPrefabs.Length != config.ColorsCount)
        {
            Debug.LogError("Stack item view prefabs are not properly configured. Please ensure that the array is populated with the correct number of prefabs.");
        }

        BuildTrayStacks();
    }

    public void BeginSession()
    {
        if (trayStacks == null || trayStacks.Count == 0)
        {
            BuildTrayStacks();
        }

        SelectActiveSlot(0);
    }

    public void HandleStackPlaced(StackController placedStack)
    {
        if (placedStack == null || trayStacks == null || trayStacks.Count == 0)
        {
            return;
        }

        trayStacks.Remove(placedStack);
        if (trayStacks.Count == 0)
        {
            BuildTrayStacks();
        }
    }

    public StackController TryGetStackFromScreenPosition(Vector2 screenPosition, Camera camera, float pickRadiusPixels)
    {
        if (trayStacks == null || trayStacks.Count == 0)
        {
            return null;
        }

        Camera rayCamera = camera != null ? camera : Camera.main;
        float maxDistanceSqr = Mathf.Max(0f, pickRadiusPixels) * Mathf.Max(0f, pickRadiusPixels);
        float bestDistanceSqr = maxDistanceSqr;
        StackController bestStack = null;
        int bestIndex = -1;

        for (int i = 0; i < trayStacks.Count; i++)
        {
            StackController candidate = trayStacks[i];
            if (candidate == null)
            {
                continue;
            }

            Vector3 candidateScreenPoint = rayCamera != null
                ? rayCamera.WorldToScreenPoint(candidate.position)
                : new Vector3(candidate.position.x, candidate.position.y, 0f);

            if (rayCamera != null && candidateScreenPoint.z < 0f)
            {
                continue;
            }

            float distanceSqr = ((Vector2)candidateScreenPoint - screenPosition).sqrMagnitude;
            if (distanceSqr <= bestDistanceSqr)
            {
                bestDistanceSqr = distanceSqr;
                bestStack = candidate;
                bestIndex = i;
            }
        }

        if (bestIndex >= 0)
        {
            activeSlotIndex = bestIndex;
        }

        return bestStack;
    }

    private void BuildTrayStacks()
    {
        int slotCount = trayView != null ? trayView.SlotCount : 3;
        trayStacks = new List<StackController>(slotCount);

        for (int slotIndex = 0; slotIndex < slotCount; slotIndex++)
        {
            StackController stack = stackFactory.CreateStackForSlot(slotIndex);
            trayAnimator.AnimateInstantiateStackToSlot(stack.GetStackView().transform);
            trayStacks.Add(stack);
        }

        activeSlotIndex = slotCount > 0 ? 0 : -1;
    }

    private void SelectActiveSlot(int slotIndex)
    {
        if (trayStacks == null || trayStacks.Count == 0)
        {
            activeSlotIndex = -1;
            return;
        }

        int safeIndex = Mathf.Clamp(slotIndex, 0, trayStacks.Count - 1);
        activeSlotIndex = safeIndex;
    }
}

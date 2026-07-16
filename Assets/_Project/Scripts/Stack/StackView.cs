using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class StackView : MonoBehaviour
{
    private enum AnimationBackend
    {
        Coroutine = 0,
        Dotween = 1
    }

    [SerializeField] private Transform itemsRoot;
    [SerializeField] private float itemVerticalOffset = 0.5f;
    [SerializeField] private SpriteRenderer shadowRenderer;
    [SerializeField] private AnimationBackend animationBackend = AnimationBackend.Coroutine;

    private IStackAnimationStrategy animator;
    private readonly List<StackItemView> itemViews = new List<StackItemView>();

    private void Awake()
    {
        if (itemsRoot == null)
        {
            itemsRoot = transform;
        }

        animator = CreateAnimationStrategy();
    }

    private IStackAnimationStrategy CreateAnimationStrategy()
    {
        switch (animationBackend)
        {
            case AnimationBackend.Dotween:
                return new DotweenStackAnimationStrategy();
            default:
                return new CoroutineStackAnimationStrategy();
        }
    }

    public void SetupItemsView(StackItemView[] stackItemViews)
    {
        if (stackItemViews == null || stackItemViews.Length == 0)
        {
            Debug.LogWarning("StackView: No stack item views provided for setup.");
            return;
        }

        itemViews.Clear();
        for (int i = 0; i < stackItemViews.Length; i++)
        {
            var itemView = stackItemViews[i];
            if (itemView != null)
            {
                itemView.transform.localPosition = new Vector3(0f, i * itemVerticalOffset, 0f);
                itemViews.Add(itemView);
                itemView.transform.SetParent(itemsRoot, false);
            }
        }
    }

    public void SetDraggingVisual(bool dragged)
    {
        if (shadowRenderer != null)
        {
            shadowRenderer.enabled = dragged;
        }
    }

    public Vector3 GetItemWorldPosition(int itemIndex)
    {
        Transform root = itemsRoot != null ? itemsRoot : transform;
        int safeIndex = Mathf.Max(0, itemIndex);
        Vector3 local = new Vector3(0f, (safeIndex + 0.5f) * itemVerticalOffset, 0f);
        return root.TransformPoint(local);
    }

    public bool TryTakeTopItemView(Transform temporaryParent, out StackItemView itemView)
    {
        itemView = null;
        if (itemViews.Count == 0)
        {
            return false;
        }

        int lastIndex = itemViews.Count - 1;
        itemView = itemViews[lastIndex];
        itemViews.RemoveAt(lastIndex);

        if (itemView == null)
        {
            return false;
        }

        if (temporaryParent != null)
        {
            itemView.transform.SetParent(temporaryParent, true);
        }

        return true;
    }

    public void AddTransferredItemView(StackItemView itemView)
    {
        if (itemView == null)
        {
            return;
        }

        Transform root = itemsRoot != null ? itemsRoot : transform;
        itemView.transform.SetParent(root, true);
        itemViews.Add(itemView);
    }

    public IEnumerator AnimateMoveTo(Vector3 targetPosition, float duration)
    {
        yield return AnimateMoveTo(targetPosition, duration, null);
    }

    public IEnumerator AnimateMoveTo(Vector3 targetPosition, float duration, Action onComplete)
    {
        if (animator == null)
        {
            Debug.LogWarning("Animator is not assigned.");
            yield break;
        }

        yield return animator.AnimateMoveTo(this, transform, targetPosition, duration, onComplete);
    }

    public void AnimateMerge(Vector3 targetPosition, float duration, Action onComplete)
    {
        if (animator == null)
        {
            Debug.LogWarning("Animator is not assigned.");
            return;
        }

        animator.AnimateMerge(this, transform, targetPosition, duration, onComplete);
    }

    public StackItemView[] GetItemViews()
    {
        return itemViews.ToArray();
    }

    public void Clear()
    {
        itemViews.Clear();
        StopAllCoroutines();
    }
}
using System;
using System.Collections;
using UnityEngine;

public sealed class DotweenStackAnimationStrategy : IStackAnimationStrategy
{
    public IEnumerator AnimateMoveTo(MonoBehaviour coroutineOwner, Transform targetTransform, Vector3 targetPosition, float duration, Action onComplete = null)
    {
#if DOTWEEN
        // DOTween implementation can be plugged in here later.
        // The strategy surface is already stable for migration.
        if (targetTransform == null)
        {
            yield break;
        }

        targetTransform.position = targetPosition;
        onComplete?.Invoke();
#else
        if (targetTransform == null)
        {
            yield break;
        }

        targetTransform.position = targetPosition;
        onComplete?.Invoke();
#endif
    }

    public void AnimateMerge(MonoBehaviour coroutineOwner, Transform targetTransform, Vector3 targetPosition, float duration, Action onComplete)
    {
#if DOTWEEN
        // DOTween implementation can be plugged in here later.
        if (targetTransform == null)
        {
            return;
        }

        targetTransform.position = targetPosition;
        onComplete?.Invoke();
#else
        if (targetTransform == null)
        {
            return;
        }

        targetTransform.position = targetPosition;
        onComplete?.Invoke();
#endif
    }

    public void Cancel(MonoBehaviour coroutineOwner)
    {
        // No active tween handle in skeleton mode.
    }
}

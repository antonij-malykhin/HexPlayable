using System;
using System.Collections;
using UnityEngine;

public sealed class CoroutineStackAnimationStrategy : IStackAnimationStrategy
{
    private Coroutine animationCoroutine;

    public IEnumerator AnimateMoveTo(MonoBehaviour coroutineOwner, Transform targetTransform, Vector3 targetPosition, float duration, Action onComplete = null)
    {
        Cancel(coroutineOwner);
        animationCoroutine = coroutineOwner.StartCoroutine(AnimateTo(targetTransform, targetPosition, duration, onComplete));
        yield return animationCoroutine;
    }

    public void AnimateMerge(MonoBehaviour coroutineOwner, Transform targetTransform, Vector3 targetPosition, float duration, Action onComplete)
    {
        Cancel(coroutineOwner);
        animationCoroutine = coroutineOwner.StartCoroutine(AnimateMergeCoroutine(targetTransform, targetPosition, duration, onComplete));
    }

    public void Cancel(MonoBehaviour coroutineOwner)
    {
        if (animationCoroutine == null || coroutineOwner == null)
        {
            return;
        }

        coroutineOwner.StopCoroutine(animationCoroutine);
        animationCoroutine = null;
    }

    private IEnumerator AnimateTo(Transform targetTransform, Vector3 targetPosition, float duration, Action onComplete)
    {
        if (targetTransform == null)
        {
            animationCoroutine = null;
            yield break;
        }

        Vector3 startPosition = targetTransform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
            float eased = progress * progress * (3f - 2f * progress);
            targetTransform.position = Vector3.LerpUnclamped(startPosition, targetPosition, eased);
            yield return null;
        }

        targetTransform.position = targetPosition;
        animationCoroutine = null;
        onComplete?.Invoke();
    }

    private IEnumerator AnimateMergeCoroutine(Transform targetTransform, Vector3 targetPosition, float duration, Action onComplete)
    {
        if (targetTransform == null)
        {
            animationCoroutine = null;
            yield break;
        }

        Vector3 startPosition = targetTransform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
            float arc = Mathf.Sin(progress * Mathf.PI);
            targetTransform.position = Vector3.Lerp(startPosition, targetPosition, progress) + Vector3.up * arc * 0.5f;
            yield return null;
        }

        targetTransform.position = targetPosition;
        animationCoroutine = null;
        onComplete?.Invoke();
    }
}

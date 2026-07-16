using System.Collections;
using UnityEngine;

public class CoroutineMergeAnimator : IMergeAnimator
{
    private readonly MonoBehaviour coroutineRunner;
    private readonly float transferArcHeight;

    public CoroutineMergeAnimator(MonoBehaviour runner, float transferArcHeight)
    {
        coroutineRunner = runner;
        this.transferArcHeight = Mathf.Max(0f, transferArcHeight);
    }

    public void AnimateItemShrink(Transform transform, float itemDuration)
    {
        if (coroutineRunner != null)
        {
            coroutineRunner.StartCoroutine(AnimateItemShrinkCoroutine(transform, itemDuration));
        }
    }

    public IEnumerator AnimateItemTransfer(Transform itemTransform, Vector3 startPosition, Vector3 endPosition, float duration)
    {
        if (coroutineRunner != null)
        {
            yield return coroutineRunner.StartCoroutine(AnimateItemTransferCoroutine(itemTransform, startPosition, endPosition, duration));
        }
    }

    private IEnumerator AnimateItemShrinkCoroutine(Transform itemTransform, float duration)
    {
        if (itemTransform == null)
        {
            throw new System.ArgumentNullException("Item transform cannot be null for transfer animation.");
        }

        Vector3 startScale = itemTransform.localScale;
        float elapsed = 0f;
        float safeDuration = Mathf.Max(0.0001f, duration);

        while (elapsed < safeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / safeDuration);
            float eased = 1f - (1f - t) * (1f - t);
            itemTransform.localScale = Vector3.LerpUnclamped(startScale, Vector3.zero, eased);
            yield return null;
        }

        //itemTransform.localScale = Vector3.zero;
        GameObject.Destroy(itemTransform.gameObject);
    }

    private IEnumerator AnimateItemTransferCoroutine(Transform itemTransform, Vector3 startPosition, Vector3 endPosition, float duration)
    {
        if (itemTransform == null)
        {
            throw new System.ArgumentNullException("Item transform cannot be null for transfer animation.");
        }

        yield return AnimateItemEdgeFlipTween(itemTransform, startPosition, endPosition, duration);
    }

    private IEnumerator AnimateItemEdgeFlipTween(Transform itemTransform, Vector3 startPosition, Vector3 endPosition, float duration)
    {
        Vector3 travel = endPosition - startPosition;
        Vector3 travelOnPlane = Vector3.ProjectOnPlane(travel, Vector3.up);

        if (travelOnPlane.sqrMagnitude < 0.000001f)
        {
            itemTransform.position = endPosition;
            yield break;
        }

        Vector3 dir = travelOnPlane.normalized;

        // Ось "ребра" для переворота в сторону движения.
        // Для обратного направления поменяй аргументы местами:
        // Vector3.Cross(dir, Vector3.up)
        Vector3 flipAxis = Vector3.Cross(Vector3.up, dir).normalized;

        Quaternion startRot = itemTransform.rotation;
        float safeDuration = Mathf.Max(0.0001f, duration);

        float elapsed = 0f;
        itemTransform.position = startPosition;

        while (elapsed < safeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / safeDuration);

            // Аналог Ease.InOutSine.
            float eased = 0.5f - 0.5f * Mathf.Cos(Mathf.PI * t);

            Vector3 basePosition = Vector3.LerpUnclamped(startPosition, endPosition, eased);
            float arcOffset = Mathf.Sin(Mathf.PI * eased) * transferArcHeight;
            itemTransform.position = basePosition + Vector3.up * arcOffset;

            float angleProgress = 180f * eased;
            itemTransform.rotation = startRot * Quaternion.AngleAxis(angleProgress, flipAxis);

            yield return null;
        }

        itemTransform.position = endPosition;
        itemTransform.rotation = startRot; // Восстанавливаем начальное вращение, чтобы не было накопления ошибок.
    }
}

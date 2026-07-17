using System.Collections;
using DG.Tweening;
using UnityEngine;

class DOTweenMergeAnimator : IMergeAnimator
{
    private readonly float transferArcHeight;

    public DOTweenMergeAnimator(float transferArcHeight = 0.5f)
    {
        this.transferArcHeight = Mathf.Max(0f, transferArcHeight);
    }

    public void AnimateItemShrink(Transform transform, float itemDuration)
    {
        if (transform == null)
        {
            return;
        }

        transform.DOScale(Vector3.zero, itemDuration).SetEase(Ease.InQuad);
    }

    public IEnumerator AnimateItemTransfer(Transform itemTransform, Vector3 startPosition, Vector3 endPosition, float duration)
    {
        if (itemTransform == null)
        {
            yield break;
        }

        yield return AnimateItemEdgeFlipTween(itemTransform, startPosition, endPosition, duration);
    }

    //Метод багует в вебе, заменил на коротину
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
        Quaternion halfRot = startRot * Quaternion.AngleAxis(90f, flipAxis);
        Quaternion endRot = startRot * Quaternion.AngleAxis(180f, flipAxis);
        Vector3 targetEuler = flipAxis * 180f;

        float safeDuration = Mathf.Max(0.0001f, duration);
        float halfDuration = safeDuration * 0.5f;

        float angleProgress = 0f;
        Sequence sequence = DOTween.Sequence();
        sequence.Join(itemTransform.DOJump(endPosition, transferArcHeight, 1, safeDuration).SetEase(Ease.InOutSine));
        sequence.Join(DOTween.To(() => angleProgress, x => angleProgress = x, 180f, safeDuration)
            .SetEase(Ease.InOutSine)
            .OnUpdate(() =>
            {
                // На каждом кадре считаем точный кватернион относительно начального вращения
                itemTransform.rotation = startRot * Quaternion.AngleAxis(angleProgress, flipAxis);
            }));

        sequence.AppendCallback(() =>
        {
            itemTransform.rotation = startRot; // Восстанавливаем начальное вращение, чтобы не было накопления ошибок.
        });
        yield return sequence.WaitForCompletion();
    }
}
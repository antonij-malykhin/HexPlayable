using System.Collections;
using UnityEngine;

public interface IMergeAnimator
{
    void AnimateItemShrink(Transform transform, float itemDuration);
    public IEnumerator AnimateItemTransfer(Transform itemTransform, Vector3 startPosition, Vector3 endPosition, float duration);
}

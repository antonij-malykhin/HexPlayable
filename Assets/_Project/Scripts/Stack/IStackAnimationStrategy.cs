using System;
using System.Collections;
using UnityEngine;

public interface IStackAnimationStrategy
{
    IEnumerator AnimateMoveTo(MonoBehaviour coroutineOwner, Transform targetTransform, Vector3 targetPosition, float duration, Action onComplete = null);
    void AnimateMerge(MonoBehaviour coroutineOwner, Transform targetTransform, Vector3 targetPosition, float duration, Action onComplete);
    void Cancel(MonoBehaviour coroutineOwner);
}

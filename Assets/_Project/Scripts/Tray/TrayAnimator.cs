using DG.Tweening;
using UnityEngine;

public class TrayAnimator
{
    private readonly float instantiateStackDuration;

    public TrayAnimator(float instantiateStackDuration)
    {
        this.instantiateStackDuration = instantiateStackDuration;
    }

    public void AnimateInstantiateStackToSlot(Transform stackViewTransform)
    {
        stackViewTransform.DOScale(Vector3.one, instantiateStackDuration);
    }
}
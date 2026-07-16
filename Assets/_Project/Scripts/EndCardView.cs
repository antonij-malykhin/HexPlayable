using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class EndCardView : MonoBehaviour
{
    public Action OnCtaClickedAction;

    [SerializeField] private GameObject endCardRoot;
    [SerializeField] private Button playNowButton;
    [SerializeField] private RectTransform maskTransform;
    [SerializeField] private float showMaskScaleFactor = 100f;
    [SerializeField] private float showMaskDuration = 0.5f;
    [SerializeField] private float buttonSizeChangeDuration = 0.5f;
    [SerializeField] private Vector3 buttonSmallSizeScale = new Vector3(0.8f, 0.8f, 0.8f);

    public void Initialize()
    {
        HideEndCard();
        playNowButton.onClick.AddListener(OnCtaClicked);
    }

    public void ShowEndCard()
    {
        if (endCardRoot != null)
        {
            endCardRoot.SetActive(true);
        }

        var sequence = DOTween.Sequence();
        sequence.Append(maskTransform.DOSizeDelta(Vector3.one * showMaskScaleFactor, showMaskDuration).SetEase(Ease.InOutCubic));
        sequence.Append(playNowButton.transform.DOScale(buttonSmallSizeScale, buttonSizeChangeDuration).SetEase(Ease.InBounce));
        sequence.Append(playNowButton.transform.DOScale(Vector3.one, buttonSizeChangeDuration).SetEase(Ease.OutBounce));
    }

    public void HideEndCard()
    {
        if (endCardRoot != null)
        {
            endCardRoot.SetActive(false);
        }
        maskTransform.sizeDelta = Vector3.zero;
    }

    public void OnCtaClicked()
    {
        LunaBridge.Track("cta_click");
        LunaBridge.InstallPlayable();
        OnCtaClickedAction?.Invoke();
    }
}

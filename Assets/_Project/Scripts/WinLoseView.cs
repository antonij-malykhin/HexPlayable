using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class WinLoseView : MonoBehaviour
{
    [SerializeField] private EndCardView endCardView;
    [SerializeField] private GameObject winRoot;
    [SerializeField] private GameObject winImage;
    [SerializeField] private Image winBackground;
    [SerializeField] private GameObject loseRoot;
    [SerializeField] private GameObject loseImage;
    [SerializeField] private Image loseBackground;
    [SerializeField] private float backgroundFadeDuration = 0.5f;
    [SerializeField] private float imageRotateDuration = 0.5f;
    [SerializeField] private float imageScaleDuration = 0.5f;
    [SerializeField] private float preShowEndCardDelay = 1.5f;

    public Action OnCtaClickedAction { get; internal set; }

    public void HideAll()
    {
        endCardView.HideEndCard();
        winRoot.SetActive(false);
        loseRoot.SetActive(false);
    }

    public void Initialize()
    {
        endCardView.Initialize();
        HideAll();
        endCardView.OnCtaClickedAction += () => OnCtaClickedAction?.Invoke();
    }

    public void ShowLose()
    {
        HideAll();
        loseBackground.color = new Color(loseBackground.color.r, loseBackground.color.g, loseBackground.color.b, 0f);
        loseImage.transform.localEulerAngles = new Vector3(0, 0, 90f);
        loseImage.transform.localScale = Vector3.zero;
        loseRoot.SetActive(true);
        loseImage.SetActive(true);
        Sequence sequence = DOTween.Sequence();
        sequence.Append(loseBackground.DOFade(.9f, backgroundFadeDuration));
        sequence.Join(loseImage.transform.DOLocalRotate(Vector3.zero, imageRotateDuration, RotateMode.FastBeyond360).SetEase(Ease.OutBack));
        sequence.Join(loseImage.transform.DOScale(Vector3.one, imageScaleDuration).SetEase(Ease.OutBack));
        float totalDelay = backgroundFadeDuration + imageRotateDuration + preShowEndCardDelay;
        ShowEndCardAfterDelay(totalDelay);
    }

    private void ShowEndCardAfterDelay(float totalDelay)
    {
        StartCoroutine(ShowEndCardAfterDelayCoroutine(totalDelay));
    }

    private IEnumerator ShowEndCardAfterDelayCoroutine(float totalDelay)
    {
        yield return new WaitForSeconds(totalDelay);
        endCardView.ShowEndCard();
    }

    public void ShowWin()
    {
        HideAll();
        winBackground.color = new Color(winBackground.color.r, winBackground.color.g, winBackground.color.b, 0f);
        winImage.transform.localEulerAngles = new Vector3(0, 0, 90f);
        winImage.transform.localScale = Vector3.zero;
        winRoot.SetActive(true);
        winImage.SetActive(true);
        Sequence sequence = DOTween.Sequence();
        sequence.Append(winBackground.DOFade(.9f, backgroundFadeDuration));
        sequence.Join(winImage.transform.DOLocalRotate(Vector3.zero, imageRotateDuration, RotateMode.FastBeyond360).SetEase(Ease.OutBack));
        sequence.Join(winImage.transform.DOScale(Vector3.one, imageScaleDuration).SetEase(Ease.OutBack));
        float totalDelay = backgroundFadeDuration + imageRotateDuration + preShowEndCardDelay;
        ShowEndCardAfterDelay(totalDelay);
    }
}

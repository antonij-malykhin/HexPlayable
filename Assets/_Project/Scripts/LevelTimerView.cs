using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

public sealed class LevelTimerView : MonoBehaviour
{
    [SerializeField] private Slider timerSlider;
    [SerializeField] private Image fillImage;
    [SerializeField] private Image sliderBoarder;
    [SerializeField] private Image clockBoarder;
    [SerializeField] private Image clockButton;
    [SerializeField] private RectTransform clockHand;
    [SerializeField] private float targetHue;
    [SerializeField] private float middleSliderTargetHue;
    [SerializeField] private float minimalSliderTargetHue;
    [SerializeField] private Material swapColorMaterial;
    [SerializeField] private Transform clockRoot;

    private LevelTimer timer;
    private float initialHandZ;
    private bool initializedHandRotation;
    private Sequence scaleSequence;
    private Sequence shakeSequence;
    private Tween sliderToMiddleColorTween;
    private TweenerCore<float, float, FloatOptions> sliderToMinimalColorTween;

    public void Initialize(LevelTimer levelTimer)
    {
        sliderBoarder.material = Instantiate(swapColorMaterial);
        clockBoarder.material = Instantiate(swapColorMaterial);
        clockButton.material = Instantiate(swapColorMaterial);
        fillImage.material = Instantiate(swapColorMaterial);
        fillImage.material.SetFloat("_HueShift", 1f);
        Unsubscribe();
        timer = levelTimer;

        CacheInitialHandRotation();

        if (timer != null)
        {
            timer.TimerTick += OnTimerTick;
            Render(1f);
        }
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void OnTimerTick(float normalized, float _)
    {
        Render(normalized);
    }

    private void Render(float normalized)
    {
        float clamped = Mathf.Clamp01(normalized);

        if (timerSlider != null)
        {
            timerSlider.SetValueWithoutNotify(clamped);
        }

        return;
        if (fillImage != null)
        {
            if (clamped < 0.7f && sliderToMiddleColorTween == null)
            {
                //sliderToMiddleColorTween = fillImage.material.DOFloat(middleSliderTargetHue, "_HueShift", 1.2f);
            }
            else if (sliderToMinimalColorTween == null && clamped <= 0.4f)
            {
                //sliderToMinimalColorTween = fillImage.material.DOFloat(minimalSliderTargetHue, "_HueShift", 1.2f);
            }

            if (clamped > 0.4f && clamped <= 0.9f && scaleSequence == null)
            {
                scaleSequence = DOTween.Sequence().SetLoops(-1, LoopType.Restart).SetDelay(0.5f);
                scaleSequence.Append(clockRoot.transform.DOScale(1.2f, 0.2f).SetEase(Ease.OutQuint));
                scaleSequence.Join(sliderBoarder.material.DOFloat(targetHue, "_HueShift", 0.2f).SetEase(Ease.OutQuint));
                scaleSequence.Join(clockBoarder.material.DOFloat(targetHue, "_HueShift", 0.2f).SetEase(Ease.OutQuint));
                scaleSequence.Join(clockButton.material.DOFloat(targetHue, "_HueShift", 0.2f).SetEase(Ease.OutQuint));
                scaleSequence.Append(clockRoot.transform.DOScale(1f, 0.2f).SetEase(Ease.InQuint));
                scaleSequence.Join(sliderBoarder.material.DOFloat(0f, "_HueShift", 0.2f).SetEase(Ease.InQuint));
                scaleSequence.Join(clockBoarder.material.DOFloat(0f, "_HueShift", 0.2f).SetEase(Ease.InQuint));
                scaleSequence.Join(clockButton.material.DOFloat(0f, "_HueShift", 0.2f).SetEase(Ease.InQuint));
            } else if (clamped <= 0.4f && shakeSequence == null)
            {
                if (scaleSequence != null)
                {
                    scaleSequence.Kill(true);
                    scaleSequence = null;
                }
                
                clockRoot.transform.DOScale(1f, 0.2f).SetEase(Ease.InQuint);
                shakeSequence = DOTween.Sequence().SetLoops(-1, LoopType.Restart);
                shakeSequence.Append(clockRoot.transform.DORotate(new Vector3(0f, 0f, 20f), 0.2f).SetEase(Ease.InOutSine));
                shakeSequence.Append(clockRoot.transform.DORotate(new Vector3(0f, 0f, -20f), 0.4f).SetEase(Ease.InOutSine));
                shakeSequence.Append(clockRoot.transform.DORotate(new Vector3(0f, 0f, 0f), 0.2f).SetEase(Ease.InOutSine));
                
                clockRoot.transform.DOMoveY(clockRoot.transform.position.y + 25f, 0.1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
            } else if (clamped <= 0f)
            {
                if (scaleSequence != null)
                {
                    scaleSequence.Kill();
                    scaleSequence = null;
                }

                if (shakeSequence != null)
                {
                    shakeSequence.Kill();
                    shakeSequence = null;
                }
            }
        }

        if (clockHand != null)
        {
            float spent = 1f - clamped;
            float handAngle = initialHandZ + spent * 360f;
            clockHand.localRotation = Quaternion.Euler(0f, 0f, handAngle);
        }
    }

    private Tween AnimateHue(Image image, float targetHue, float duration)
    {
        // Получаем текущие значения насыщенности и яркости вашего спрайта
        Color.RGBToHSV(image.color, out float currentH, out float currentS, out float currentV);

        // Плавно меняем только Hue (оттенок), сохраняя яркость и насыщенность оригинального спрайта
        return DOTween.To(() => currentH, x => {
            Color newColor = Color.HSVToRGB(x, currentS, currentV);
            image.color = newColor;
        }, targetHue, duration);
    }

    private void CacheInitialHandRotation()
    {
        if (initializedHandRotation || clockHand == null)
        {
            return;
        }

        initialHandZ = clockHand.localEulerAngles.z;
        initializedHandRotation = true;
    }

    private void Unsubscribe()
    {
        if (timer != null)
        {
            timer.TimerTick -= OnTimerTick;
        }
    }
}
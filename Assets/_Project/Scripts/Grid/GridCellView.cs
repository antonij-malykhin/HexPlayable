using System.Collections;
using UnityEngine;

public sealed class GridCellView : MonoBehaviour
{
    [SerializeField] private Transform targetTransformScaleChange;
    [SerializeField] private MeshRenderer highlightRenderer;
    [SerializeField] private Color highlightIdleColor = new Color(1f, 1f, 1f, 0f);
    [SerializeField] private Color highlightHoverColor = new Color(1f, 1f, 1f, 1f);

    private Coroutine hoverAnimationCoroutine;
    private MaterialPropertyBlock highlightPropertyBlock;
    private Vector3 baseScale = Vector3.one;
    private float hoverScaleMultiplier = 3f;
    private float hoverEnterDuration = 0.12f;
    private float hoverExitDuration = 0.1f;
    private bool isHovered;
    private Color currentHighlightColor;
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    private void Awake()
    {
        baseScale = targetTransformScaleChange.localScale;
        highlightPropertyBlock = new MaterialPropertyBlock();
        currentHighlightColor = highlightIdleColor;
        ApplyHighlightColor(currentHighlightColor);
    }

    public void Initialize(HexCoord coord, Vector3 worldPosition, Transform parent)
    {
        name = $"Cell_{coord.Q}_{coord.R}";
        transform.SetParent(parent, false);
        transform.position = worldPosition;
        baseScale = targetTransformScaleChange.localScale;
        ResetHoverImmediate();
    }

    public void ConfigureHoverAnimation(float scaleMultiplier, float enterDuration, float exitDuration)
    {
        hoverScaleMultiplier = Mathf.Max(1f, scaleMultiplier);
        hoverEnterDuration = Mathf.Max(0.01f, enterDuration);
        hoverExitDuration = Mathf.Max(0.01f, exitDuration);
    }

    public void SetHoverState(bool hovered)
    {
        if (isHovered == hovered)
        {
            return;
        }

        isHovered = hovered;
        if (hoverAnimationCoroutine != null)
        {
            StopCoroutine(hoverAnimationCoroutine);
            hoverAnimationCoroutine = null;
        }


        float duration = isHovered ? hoverEnterDuration : hoverExitDuration;
        Vector3 targetScale = isHovered ? baseScale * hoverScaleMultiplier : baseScale;
        hoverAnimationCoroutine = StartCoroutine(AnimateScale(targetScale, duration));
    }

    public void ResetHoverImmediate()
    {
        if (hoverAnimationCoroutine != null)
        {
            StopCoroutine(hoverAnimationCoroutine);
            hoverAnimationCoroutine = null;
        }

        isHovered = false;
        targetTransformScaleChange.localScale = baseScale;
        currentHighlightColor = highlightIdleColor;
        ApplyHighlightColor(currentHighlightColor);
    }


    private IEnumerator AnimateScale(Vector3 targetScale, float duration)
    {
        float startZ = targetTransformScaleChange.localScale.z;
        float targetZ = targetScale.z;
        Color startColor = currentHighlightColor;
        Color targetColor = isHovered ? highlightHoverColor : highlightIdleColor;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
            float eased = t * t * (3f - 2f * t);

            float z = Mathf.LerpUnclamped(startZ, targetZ, eased);
            targetTransformScaleChange.localScale = new Vector3(baseScale.x, baseScale.y, z);

            currentHighlightColor = Color.LerpUnclamped(startColor, targetColor, eased);
            ApplyHighlightColor(currentHighlightColor);
            yield return null;
        }

        targetTransformScaleChange.localScale = new Vector3(baseScale.x, baseScale.y, targetZ);
        currentHighlightColor = targetColor;
        ApplyHighlightColor(currentHighlightColor);
        hoverAnimationCoroutine = null;
    }

    private void ApplyHighlightColor(Color color)
    {
        if (highlightRenderer == null)
        {
            return;
        }

        int materialCount = highlightRenderer.sharedMaterials != null ? highlightRenderer.sharedMaterials.Length : 0;
        if (materialCount == 0)
        {
            highlightRenderer.GetPropertyBlock(highlightPropertyBlock);
            highlightPropertyBlock.SetColor(BaseColorId, color);
            highlightPropertyBlock.SetColor(ColorId, color);
            highlightRenderer.SetPropertyBlock(highlightPropertyBlock);
            return;
        }

        for (int i = 0; i < materialCount; i++)
        {
            highlightRenderer.GetPropertyBlock(highlightPropertyBlock, i);
            highlightPropertyBlock.SetColor(BaseColorId, color);
            highlightPropertyBlock.SetColor(ColorId, color);
            highlightRenderer.SetPropertyBlock(highlightPropertyBlock, i);
        }
    }
}

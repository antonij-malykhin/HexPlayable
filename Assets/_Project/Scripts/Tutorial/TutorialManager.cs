using System.Collections;
using UnityEngine;

public sealed class TutorialManager : MonoBehaviour
{
    [SerializeField] private GameObject darkOverlay;
    [SerializeField] private GameObject handHint;
    [SerializeField] private float idleRestartDelay = 2f;
    [SerializeField] private float handMoveDuration = 0.8f;
    [SerializeField] private float handPressDuration = 0.18f;
    [SerializeField] private float handReturnDuration = 0.6f;
    [SerializeField] private float handLoopPause = 0.2f;
    [SerializeField] private float handPressedScale = 0.85f;
    [SerializeField] private float delayAfterPress= 0.1f;

    private GameManager gameManager;
    private Coroutine idleRoutine;
    private Coroutine handRoutine;
    private Vector3 handDefaultScale = Vector3.one;
    private bool tutorialCompleted;
    private bool isTutorialVisible;

    private void Awake()
    {
        if (handHint != null)
        {
            handDefaultScale = handHint.transform.localScale;
        }
    }

    public void Initialize(GameManager manager)
    {
        gameManager = manager;
    }

    public void BeginTutorial()
    {
        if (tutorialCompleted || gameManager == null || gameManager.State != GameManager.GameState.Tutorial)
        {
            return;
        }

        SetTutorialVisible(true);
        LunaBridge.Track("tutorial_start");
    }

    public void NotifyStackPickedFromTray()
    {
        if (!ShouldHandleTutorialInput())
        {
            return;
        }

        SetTutorialVisible(false);
        if (idleRoutine != null)
        {
            StopCoroutine(idleRoutine);
            idleRoutine = null;
        }
    }

    public void NotifyPlacementAttemptResult(bool placedSuccessfully)
    {
        if (!ShouldHandleTutorialInput())
        {
            return;
        }

        if (placedSuccessfully)
        {
            CompleteTutorial();
            return;
        }

        ResetIdleTimer();
    }

    public void CompleteTutorial()
    {
        if (tutorialCompleted)
        {
            return;
        }

        tutorialCompleted = true;
        SetTutorialVisible(false);
        if (idleRoutine != null)
        {
            StopCoroutine(idleRoutine);
            idleRoutine = null;
        }

        gameManager?.CompleteTutorial();
    }

    private void ResetIdleTimer()
    {
        if (idleRoutine != null)
        {
            StopCoroutine(idleRoutine);
        }

        idleRoutine = StartCoroutine(RunIdleTimer());
    }

    private IEnumerator RunIdleTimer()
    {
        yield return new WaitForSeconds(idleRestartDelay);

        if (ShouldHandleTutorialInput())
        {
            SetTutorialVisible(true);
        }

        idleRoutine = null;
    }

    private IEnumerator RunHandLoop()
    {
        while (isTutorialVisible)
        {
            if (!TryGetHintPath(out Vector3 start, out Vector3 end))
            {
                yield return null;
                continue;
            }

            SetHandPosition(start);
            SetHandScale(1f);

            float pressDuration = Mathf.Max(0.05f, handPressDuration);
            float pressElapsed = 0f;

            while (pressElapsed < pressDuration && isTutorialVisible)
            {
                float t = Mathf.Clamp01(pressElapsed / pressDuration);
                float eased = Mathf.SmoothStep(0f, 1f, t);
                float pressScale = Mathf.Lerp(1f, handPressedScale, eased);

                SetHandScale(pressScale);

                pressElapsed += Time.deltaTime;
                yield return null;
            }

            SetHandPosition(start);
            SetHandScale(handPressedScale);
            yield return new WaitForSeconds(delayAfterPress);

            float duration = Mathf.Max(0.05f, handMoveDuration);
            float moveToCellElapsed = 0f;

            while (moveToCellElapsed < duration && isTutorialVisible)
            {
                float t = Mathf.Clamp01(moveToCellElapsed / duration);
                float eased = Mathf.SmoothStep(0f, 1f, t);
                Vector3 currentPosition = Vector3.Lerp(start, end, eased);

                SetHandPosition(currentPosition);

                moveToCellElapsed += Time.deltaTime;
                yield return null;
            }

            SetHandPosition(end);

            float releaseDuration = Mathf.Max(0.05f, handPressDuration);
            float releaseElapsed = 0f;

            while (releaseElapsed < releaseDuration && isTutorialVisible)
            {
                float t = Mathf.Clamp01(releaseElapsed / releaseDuration);
                float eased = Mathf.SmoothStep(0f, 1f, t);
                float releaseScale = Mathf.Lerp(handPressedScale, 1f, eased);

                SetHandScale(releaseScale);

                releaseElapsed += Time.deltaTime;
                yield return null;
            }

            SetHandScale(1f);
            yield return new WaitForSeconds(delayAfterPress);

            float returnDuration = Mathf.Max(0.05f, handReturnDuration);
            float returnElapsed = 0f;

            while (returnElapsed < returnDuration && isTutorialVisible)
            {
                float t = Mathf.Clamp01(returnElapsed / returnDuration);
                float eased = Mathf.SmoothStep(0f, 1f, t);
                Vector3 returnPosition = Vector3.Lerp(end, start, eased);

                SetHandPosition(returnPosition);

                returnElapsed += Time.deltaTime;
                yield return null;
            }

            SetHandPosition(start);

            if (handLoopPause > 0f)
            {
                yield return new WaitForSeconds(handLoopPause);
            }
        }
    }

    private bool TryGetHintPath(out Vector3 startPosition, out Vector3 endPosition)
    {
        startPosition = Vector3.zero;
        endPosition = Vector3.zero;

        if (gameManager == null || gameManager.TrayController == null || gameManager.GridController == null)
        {
            return false;
        }

        StackController activeStack = gameManager.TrayController.ActiveStack;
        if (activeStack == null)
        {
            return false;
        }

        HexCoord targetCoord = gameManager.GridController.GetRandomEmptyCell();
        if (!gameManager.GridController.IsWithinBounds(targetCoord))
        {
            return false;
        }

        Vector3 trayWorld = activeStack.position + new Vector3(0f, 0.1f, 0f);
        Vector3 cellWorld = gameManager.GridController.GetWorldPosition(targetCoord, 0.5f);

        return TryConvertWorldToHandSpace(trayWorld, out startPosition)
            && TryConvertWorldToHandSpace(cellWorld, out endPosition);
    }

    private bool TryConvertWorldToHandSpace(Vector3 worldPosition, out Vector3 handSpacePosition)
    {
        handSpacePosition = worldPosition;
        if (handHint == null)
        {
            return false;
        }

        RectTransform handRect = handHint.transform as RectTransform;
        if (handRect == null)
        {
            handSpacePosition = worldPosition;
            return true;
        }

        Canvas canvas = handRect.GetComponentInParent<Canvas>();
        Camera worldCamera = Camera.main;
        if (worldCamera == null)
        {
            return false;
        }

        Vector3 screenPoint = worldCamera.WorldToScreenPoint(worldPosition);
        RectTransform parentRect = handRect.parent as RectTransform;
        if (parentRect == null)
        {
            handSpacePosition = screenPoint;
            return true;
        }

        Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
            ? canvas.worldCamera
            : null;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPoint, uiCamera, out Vector2 localPoint))
        {
            return false;
        }

        handSpacePosition = localPoint;
        return true;
    }

    private void SetHandPosition(Vector3 position)
    {
        if (handHint == null)
        {
            return;
        }

        RectTransform handRect = handHint.transform as RectTransform;
        if (handRect != null)
        {
            handRect.anchoredPosition = new Vector2(position.x, position.y);
            return;
        }

        handHint.transform.position = position;
    }

    private void SetHandScale(float scaleFactor)
    {
        if (handHint == null)
        {
            return;
        }

        handHint.transform.localScale = handDefaultScale * scaleFactor;
    }

    private void SetTutorialVisible(bool visible)
    {
        if (isTutorialVisible == visible)
        {
            return;
        }

        isTutorialVisible = visible;

        if (darkOverlay != null)
        {
            darkOverlay.SetActive(visible);
        }

        if (handHint != null)
        {
            handHint.SetActive(visible);
        }

        if (visible)
        {
            if (handRoutine != null)
            {
                StopCoroutine(handRoutine);
            }

            handRoutine = StartCoroutine(RunHandLoop());
        }
        else
        {
            if (handRoutine != null)
            {
                StopCoroutine(handRoutine);
                handRoutine = null;
            }

            SetHandScale(1f);
        }
    }

    private bool ShouldHandleTutorialInput()
    {
        return !tutorialCompleted && gameManager != null && gameManager.State == GameManager.GameState.Tutorial;
    }
}

using UnityEngine;

public class EntryPoint : MonoBehaviour
{
    [SerializeField] private int targetFrameRate = 60;
    [SerializeField] private GameConfig config;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GridController gridController;
    [SerializeField] private InputController inputController;
    [SerializeField] private TrayController trayController;
    [SerializeField] private MergeResolver mergeResolver;
    [SerializeField] private TutorialManager tutorialManager;
    [SerializeField] private WinLoseView winLoseView;
    [SerializeField] private LevelTimer levelTimer;
    [SerializeField] private LevelTimerView levelTimerView;
    [SerializeField] private Transform poolRoot;

    private void Awake()
    {
        Application.targetFrameRate = targetFrameRate;
        QualitySettings.vSyncCount = 0; 
        gameManager.Initialize(config,
            gridController,
            inputController,
            trayController,
            mergeResolver,
            tutorialManager,
            winLoseView,
            levelTimer,
            levelTimerView,
            poolRoot);
    }

    private void Start()
    {
        gameManager.BeginGame(true);
    }
}

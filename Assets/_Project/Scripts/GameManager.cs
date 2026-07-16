using UnityEngine;

public sealed class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Init,
        Tutorial,
        Playing,
        EndCard
    }

    public enum LevelResult
    {
        Complete,
        Failed
    }

    private GameConfig config;
    private GridController gridController;
    private InputController inputController;
    private TrayController trayController;
    private MergeResolver mergeResolver;
    private TutorialManager tutorialManager;
    private WinLoseView winLoseView;
    private LevelTimer levelTimer;
    private LevelTimerView levelTimerView;

    public GameConfig Config => config;
    public GridController GridController => gridController;
    public TrayController TrayController => trayController;
    public TutorialManager TutorialManager => tutorialManager;
    public GameState State { get; private set; } = GameState.Init;
    public HexCoord LastCellReadyForAttach { get; private set; }

    private bool gameEnded;
    private IPlayableService playableService;

    public void Initialize(GameConfig gameConfig,
        GridController grid,
        InputController input,
        TrayController tray,
        MergeResolver merge,
        TutorialManager tutorial,
        WinLoseView winLoseView,
        LevelTimer timer,
        LevelTimerView timerView,
        Transform poolRoot)
    {
        config = gameConfig;
        gridController = grid;
        inputController = input;
        trayController = tray;
        mergeResolver = merge;
        tutorialManager = tutorial;
        this.winLoseView = winLoseView;
        levelTimer = timer;
        levelTimerView = timerView;
        playableService = new LunaPlayableService();

        StackPool stackPool = new StackPool(poolRoot);

        IStackFactory stackFactory = new StackFactory(stackPool, config, config.StackItemViewPrefabs, config.StackViewPrefab, tray.TrayView);
        gridController.Initialize(config, stackFactory);
        inputController.Initialize(this);
        trayController.Initialize(stackFactory, config);
        mergeResolver.Initialize(this, gridController, config);
        tutorialManager.Initialize(this);
        this.winLoseView.Initialize();
        this.winLoseView.OnCtaClickedAction += OnCtaClicked;
        levelTimer.Initialize(config != null ? config.LevelDurationSeconds : 60f);
        levelTimer.TimerCompleted -= OnLevelTimerCompleted;
        levelTimer.TimerCompleted += OnLevelTimerCompleted;
        levelTimerView.Initialize(levelTimer);
        

        SetState(GameState.Init);
    }

    private void OnCtaClicked()
    {
        playableService?.InstallFullGame();
    }

    public void BeginGame(bool withTutorial)
    {
        gameEnded = false;
        levelTimer.ResetTimer();
        trayController.BeginSession();
        
        if (withTutorial)
        {
            SetState(GameState.Tutorial);
            tutorialManager.BeginTutorial();
            winLoseView.HideAll();
        }
        else
        {
            SkipTutorial();
        }
    }

    public void CompleteTutorial()
    {
        SetState(GameState.Playing);
    }

    public void SkipTutorial()
    {
        SetState(GameState.Playing);
    }

    public void ShowEndCard()
    {
        ShowEndCard(LevelResult.Complete);
    }

    public void ShowEndCard(LevelResult levelResult)
    {
        if (gameEnded)
        {
            return;
        }

        gameEnded = true;
        SetState(GameState.EndCard);
        playableService.GameEnded();

        if (levelResult == LevelResult.Complete)
        {
            winLoseView.ShowWin();
        }
        else
        {
            winLoseView.ShowLose();
        }
    }

    public void OnStackPlaced(StackController placedStack)
    {
        trayController.HandleStackPlaced(placedStack);
        mergeResolver.ResolveCurrentPlacement(LastCellReadyForAttach);
    }

    public void RegisterPlacement(HexCoord coord)
    {
        LastCellReadyForAttach = coord;
    }

    public void OnLevelTimerExpired()
    {
        if (State != GameState.Playing)
        {
            return;
        }

        ShowEndCard(LevelResult.Failed);
    }

    private void OnLevelTimerCompleted()
    {
        OnLevelTimerExpired();
    }

    private void SetState(GameState newState)
    {
        if (State == GameState.Playing && newState != GameState.Playing)
        {
            levelTimer?.StopTimer();
        }

        State = newState;

        if (State == GameState.Playing && !gameEnded)
        {
            levelTimer?.StartTimer();
        }
    }

    private void OnDestroy()
    {
        levelTimer.TimerCompleted -= OnLevelTimerCompleted;
    }
}

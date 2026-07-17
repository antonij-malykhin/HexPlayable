public class LunaPlayableService : IPlayableService
{
    public void GameEnded()
    {
        #if !UNITY_EDITOR
        Luna.Unity.LifeCycle.GameEnded();
        #endif
    }

    public void InstallFullGame()
    {
        #if !UNITY_EDITOR
        Luna.Unity.Playable.InstallFullGame();
        #endif
    }
        
}
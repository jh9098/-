using UnityEngine.SceneManagement;

namespace OnulNori.Core
{
    public static class SceneFlowManager
    {
        public static void LoadSplash()
        {
            AppBootstrap.EnsureRuntime();
            SceneManager.LoadScene(SceneIds.Splash);
        }

        public static void LoadOnboarding()
        {
            AppBootstrap.EnsureRuntime();
            SceneManager.LoadScene(SceneIds.Onboarding);
        }

        public static void LoadMain()
        {
            AppBootstrap.EnsureRuntime();
            SceneManager.LoadScene(SceneIds.Main);
        }

        public static void LoadPlay(string gameId)
        {
            AppBootstrap.EnsureRuntime();
            SessionContext.SelectGame(gameId);
            SceneManager.LoadScene(SceneIds.Play);
        }
    }
}

using System.Collections.Generic;

namespace OnulNori.Core
{
    public static class SceneIds
    {
        public const string Splash = "SplashScene";
        public const string Onboarding = "OnboardingScene";
        public const string Main = "MainScene";
        public const string Play = "PlayScene";

        public static readonly IReadOnlyList<string> All = new[]
        {
            Splash,
            Onboarding,
            Main,
            Play
        };
    }
}

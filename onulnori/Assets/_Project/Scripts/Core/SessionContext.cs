namespace OnulNori.Core
{
    public static class SessionContext
    {
        public static string SelectedGameId = "animal_sound_001";

        public static void SelectGame(string gameId)
        {
            SelectedGameId = string.IsNullOrWhiteSpace(gameId) ? "animal_sound_001" : gameId;
        }
    }
}

using System;

namespace OnulNori.Data
{
    [Serializable]
    public class PlaySessionModel
    {
        public string gameId;
        public string playedAt;
        public bool completed;
        public int totalQuestions;
        public int correctFirstTry;
        public int totalTapCount;
        public float playSeconds;
        public bool replayed;
    }
}

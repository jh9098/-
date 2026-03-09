using System;

namespace OnulNori.Data
{
    [Serializable]
    public class GameMetaModel
    {
        public string gameId;
        public string title;
        public string category;
        public int durationMin;
        public string description;
        public bool isImplemented;
    }
}

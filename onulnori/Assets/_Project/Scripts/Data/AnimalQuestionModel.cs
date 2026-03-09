using System;

namespace OnulNori.Data
{
    [Serializable]
    public class AnimalQuestionModel
    {
        public string questionId;
        public string answerId;
        public string prompt;
        public string audioResourcePath;
        public string[] optionIds;
    }
}

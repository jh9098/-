using System;

namespace OnulNori.Data
{
    [Serializable]
    public class GuideItemModel
    {
        public string guideId;
        public string category;
        public int minMonths;
        public int maxMonths;
        public string title;
        public string body;
    }
}

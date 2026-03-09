using System;
using System.Collections.Generic;

namespace OnulNori.Data
{
    [Serializable]
    public class AppSaveState
    {
        public UserProfileModel userProfile = new UserProfileModel();
        public List<PlaySessionModel> playSessions = new List<PlaySessionModel>();
        public List<string> completedGameIds = new List<string>();
        public List<CategoryPlayCountModel> categoryPlayCounts = new List<CategoryPlayCountModel>();
    }
}

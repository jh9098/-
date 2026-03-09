using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OnulNori.Data;
using UnityEngine;

namespace OnulNori.Services
{
    public static class LocalSaveManager
    {
        private const string FileName = "onulnori_save.json";
        private static AppSaveState _state;

        public static AppSaveState State
        {
            get
            {
                if (_state == null)
                {
                    Load();
                }

                return _state;
            }
        }

        private static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

        public static void Load()
        {
            if (_state != null)
            {
                return;
            }

            if (File.Exists(FilePath))
            {
                var json = File.ReadAllText(FilePath);
                _state = JsonUtility.FromJson<AppSaveState>(json);
            }

            _state ??= new AppSaveState();
            _state.userProfile ??= new UserProfileModel();
            _state.playSessions ??= new List<PlaySessionModel>();
            _state.completedGameIds ??= new List<string>();
            _state.categoryPlayCounts ??= new List<CategoryPlayCountModel>();
        }

        public static void Save()
        {
            var json = JsonUtility.ToJson(State, true);
            File.WriteAllText(FilePath, json);
        }

        public static UserProfileModel GetUserProfile()
        {
            return State.userProfile;
        }

        public static void SaveUserProfile(string childName, int months, bool firstLaunchDone)
        {
            State.userProfile.childName = string.IsNullOrWhiteSpace(childName) ? "우리 아이" : childName.Trim();
            State.userProfile.months = Mathf.Clamp(months, 12, 84);
            State.userProfile.firstLaunchDone = firstLaunchDone;
            Save();
        }

        public static void AddPlaySession(PlaySessionModel session)
        {
            if (session == null)
            {
                return;
            }

            State.playSessions.Add(session);

            var game = GameCatalogService.GetById(session.gameId);
            var categoryCount = State.categoryPlayCounts.FirstOrDefault(x => x.category == game.category);
            if (categoryCount == null)
            {
                categoryCount = new CategoryPlayCountModel { category = game.category, count = 0 };
                State.categoryPlayCounts.Add(categoryCount);
            }

            categoryCount.count += 1;

            if (session.completed && !State.completedGameIds.Contains(session.gameId))
            {
                State.completedGameIds.Add(session.gameId);
            }

            Save();
        }

        public static bool HasCompletedGame(string gameId)
        {
            return State.completedGameIds.Contains(gameId);
        }

        public static List<PlaySessionModel> GetRecentSessions(int count)
        {
            return State.playSessions
                .OrderByDescending(x => ParseDateSafe(x.playedAt))
                .Take(count)
                .ToList();
        }

        public static int GetCategoryPlayCount(string category)
        {
            var hit = State.categoryPlayCounts.FirstOrDefault(x => x.category == category);
            return hit == null ? 0 : hit.count;
        }

        public static string GetMostPlayedCategory()
        {
            var best = State.categoryPlayCounts
                .OrderByDescending(x => x.count)
                .FirstOrDefault();
            return best == null ? string.Empty : best.category;
        }

        public static void ResetAll()
        {
            _state = new AppSaveState();
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
            }
        }

        private static DateTime ParseDateSafe(string value)
        {
            if (DateTime.TryParse(value, out var parsed))
            {
                return parsed;
            }

            return DateTime.MinValue;
        }
    }
}

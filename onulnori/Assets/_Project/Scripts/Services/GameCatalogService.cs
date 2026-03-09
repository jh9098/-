using System.Collections.Generic;
using System.Linq;
using OnulNori.Data;

namespace OnulNori.Services
{
    public static class GameCatalogService
    {
        private static readonly List<GameMetaModel> _games = new List<GameMetaModel>
        {
            new GameMetaModel
            {
                gameId = "animal_sound_001",
                title = "동물 소리 맞추기",
                category = "동물",
                durationMin = 3,
                description = "소리를 듣고 같은 동물을 찾아보는 놀이예요.",
                isImplemented = true
            },
            new GameMetaModel
            {
                gameId = "color_tap_001",
                title = "색깔 톡톡 놀이",
                category = "색깔",
                durationMin = 2,
                description = "짧고 가볍게 반응하는 색깔 놀이예요.",
                isImplemented = false
            },
            new GameMetaModel
            {
                gameId = "shape_find_001",
                title = "모양 찾기",
                category = "모양",
                durationMin = 3,
                description = "원을 누르고 세모를 고르는 기초 놀이예요.",
                isImplemented = false
            }
        };

        public static IReadOnlyList<GameMetaModel> GetAllGames()
        {
            return _games;
        }

        public static GameMetaModel GetById(string gameId)
        {
            return _games.FirstOrDefault(x => x.gameId == gameId) ?? _games[0];
        }

        public static IReadOnlyList<string> GetCategories()
        {
            return new[] { "전체", "동물", "색깔", "모양", "생활", "감각", "언어" };
        }

        public static IReadOnlyList<GameMetaModel> FilterByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category) || category == "전체")
            {
                return _games;
            }

            return _games.Where(x => x.category == category).ToList();
        }
    }
}

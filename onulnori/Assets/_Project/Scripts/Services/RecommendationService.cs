using System.Linq;
using OnulNori.Data;

namespace OnulNori.Services
{
    public static class RecommendationService
    {
        public static RecommendationResult Build()
        {
            var profile = LocalSaveManager.GetUserProfile();
            var recent = LocalSaveManager.GetRecentSessions(1).FirstOrDefault();
            var mostPlayedCategory = LocalSaveManager.GetMostPlayedCategory();

            var result = new RecommendationResult
            {
                primaryGameId = "animal_sound_001",
                secondaryGameId = "color_tap_001",
                headline = profile.months <= 30
                    ? "오늘은 짧고 바로 반응하는 놀이가 잘 맞아요"
                    : "오늘은 듣고 고르는 놀이로 가볍게 시작해보세요",
                subline = string.IsNullOrWhiteSpace(mostPlayedCategory)
                    ? "대표 놀이 1개부터 천천히 익히는 흐름으로 가면 충분해요."
                    : $"최근엔 {mostPlayedCategory} 카테고리에 더 잘 반응했어요.",
                recentReactionText = recent == null
                    ? "아직 플레이 기록이 없어요. 오늘 첫 반응을 남겨보세요."
                    : recent.correctFirstTry >= 3
                        ? "최근에는 듣고 바로 고르는 반응이 꽤 좋았어요."
                        : "최근에는 다시 듣고 천천히 고르는 흐름이 잘 맞았어요.",
                parentTipText = profile.months <= 30
                    ? "설명은 짧게, 칭찬은 크게 해주세요."
                    : "정답보다 놀이 루프를 마무리하는 경험이 더 중요해요."
            };

            if (recent != null && recent.gameId == result.primaryGameId)
            {
                result.secondaryGameId = "shape_find_001";
            }

            return result;
        }
    }
}

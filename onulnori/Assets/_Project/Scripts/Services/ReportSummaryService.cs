using System.Linq;
using OnulNori.Data;

namespace OnulNori.Services
{
    public static class ReportSummaryService
    {
        public static ReportSummaryModel Build()
        {
            var recent = LocalSaveManager.GetRecentSessions(1).FirstOrDefault();
            var mostPlayedCategory = LocalSaveManager.GetMostPlayedCategory();

            if (recent == null)
            {
                return new ReportSummaryModel
                {
                    recentReaction = "아직 기록이 없어요. 첫 놀이를 해보면 최근 반응이 여기에 표시돼요.",
                    frequentPlayText = "자주 한 놀이가 아직 없어요.",
                    recommendedNext = "동물 소리 맞추기로 첫 루프를 시작해보세요.",
                    note = "리포트는 진단이 아니라 생활형 요약이에요."
                };
            }

            var recentGame = GameCatalogService.GetById(recent.gameId);
            var frequentPlay = string.IsNullOrWhiteSpace(mostPlayedCategory)
                ? recentGame.category
                : mostPlayedCategory;

            return new ReportSummaryModel
            {
                recentReaction = recent.correctFirstTry >= 3
                    ? "최근에는 듣고 바로 고르는 반응이 자연스러웠어요."
                    : "최근에는 다시 듣고 천천히 고르는 흐름이 잘 맞았어요.",
                frequentPlayText = $"자주 한 놀이 카테고리: {frequentPlay}",
                recommendedNext = recent.gameId == "animal_sound_001"
                    ? "다음에는 색깔처럼 더 짧은 놀이로 이어가도 좋아요."
                    : "대표 놀이인 동물 소리 맞추기로 다시 돌아와도 좋아요.",
                note = "아이의 상태를 판단하기보다, 오늘 잘 맞았던 흐름을 가볍게 기억해두는 용도로 보세요."
            };
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using OnulNori.Data;

namespace OnulNori.Services
{
    public static class GuideContentService
    {
        private static readonly List<GuideItemModel> _guides = new List<GuideItemModel>
        {
            new GuideItemModel
            {
                guideId = "guide_month_24_30_01",
                category = "월령 가이드",
                minMonths = 24,
                maxMonths = 30,
                title = "짧고 바로 반응하는 놀이부터 시작해보세요",
                body = "이 시기에는 길게 설명하기보다 바로 듣고 바로 누를 수 있는 놀이가 잘 맞아요. 정답을 맞히는 것보다 같이 반응하는 흐름이 더 중요해요."
            },
            new GuideItemModel
            {
                guideId = "guide_month_24_36_02",
                category = "부모 팁",
                minMonths = 24,
                maxMonths = 36,
                title = "칭찬은 크게, 틀렸다는 표현은 작게",
                body = "오답이 나와도 빨간 경고나 큰 실패 표현보다 다시 들어보자고 유도하는 편이 더 좋아요. 오늘놀이는 안심형 피드백을 기본으로 잡아요."
            },
            new GuideItemModel
            {
                guideId = "guide_theme_animal_01",
                category = "주제별 가이드",
                minMonths = 18,
                maxMonths = 48,
                title = "동물 놀이는 책이나 인형과 연결하면 더 좋아요",
                body = "앱에서 소리를 듣고 끝내지 말고, 끝난 뒤 그림책이나 인형 중 같은 동물을 같이 찾아보면 생활형 놀이로 자연스럽게 확장돼요."
            }
        };

        public static IReadOnlyList<GuideItemModel> GetGuidesForMonths(int months)
        {
            return _guides.Where(x => months >= x.minMonths && months <= x.maxMonths).ToList();
        }
    }
}

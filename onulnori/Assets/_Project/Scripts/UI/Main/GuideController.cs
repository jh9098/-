using OnulNori.Services;
using OnulNori.UI.Common;
using TMPro;
using UnityEngine;

namespace OnulNori.UI.Main
{
    public class GuideController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI introText;
        [SerializeField] private RectTransform guideListRoot;

        public void Initialize()
        {
            RefreshView();
        }

        public void RefreshView()
        {
            var months = LocalSaveManager.GetUserProfile().months;
            introText.text = $"{months}개월 기준으로 가볍게 참고할 수 있는 부모 팁을 보여드려요.";
            TmpUiHelpers.ClearChildren(guideListRoot);
            var guides = GuideContentService.GetGuidesForMonths(months);
            foreach (var guide in guides)
            {
                var card = TmpUiHelpers.CreateCard(guideListRoot, $"Guide_{guide.guideId}");
                TmpUiHelpers.CreateText(card.transform, "Category", guide.category, 22);
                TmpUiHelpers.CreateText(card.transform, "Title", guide.title, 30, FontStyles.Bold);
                TmpUiHelpers.CreateText(card.transform, "Body", guide.body, 24);
            }
        }
    }
}

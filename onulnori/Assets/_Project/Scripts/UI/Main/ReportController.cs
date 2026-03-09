using OnulNori.Services;
using TMPro;
using UnityEngine;

namespace OnulNori.UI.Main
{
    public class ReportController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI recentReactionText;
        [SerializeField] private TextMeshProUGUI frequentPlayText;
        [SerializeField] private TextMeshProUGUI recommendedNextText;
        [SerializeField] private TextMeshProUGUI noteText;

        public void Initialize()
        {
            RefreshView();
        }

        public void RefreshView()
        {
            var summary = ReportSummaryService.Build();
            recentReactionText.text = summary.recentReaction;
            frequentPlayText.text = summary.frequentPlayText;
            recommendedNextText.text = summary.recommendedNext;
            noteText.text = summary.note;
        }
    }
}

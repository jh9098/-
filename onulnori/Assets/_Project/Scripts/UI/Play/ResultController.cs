using OnulNori.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OnulNori.UI.Play
{
    public class ResultController : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button otherGamesButton;
        [SerializeField] private Button parentHomeButton;

        public Button ReplayButton => replayButton;
        public Button OtherGamesButton => otherGamesButton;
        public Button ParentHomeButton => parentHomeButton;

        public void Show(PlaySessionModel session)
        {
            root.SetActive(true);
            titleText.text = "루루와 함께 끝까지 했어요!";
            bodyText.text = $"총 {session.totalQuestions}문제를 마쳤고, 처음에 바로 맞힌 문제는 {session.correctFirstTry}개였어요.\n오늘도 짧고 기분 좋게 마무리했어요.";
        }

        public void Hide()
        {
            root.SetActive(false);
        }
    }
}

using System.Collections;
using OnulNori.Core;
using OnulNori.Data;
using OnulNori.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OnulNori.UI.Play
{
    public class PlaySceneController : MonoBehaviour
    {
        [SerializeField] private GameObject startPanel;
        [SerializeField] private GameObject questionPanel;
        [SerializeField] private GameObject feedbackPanel;
        [SerializeField] private ResultController resultController;

        [SerializeField] private TextMeshProUGUI startTitleText;
        [SerializeField] private TextMeshProUGUI startBodyText;
        [SerializeField] private Button startButton;

        [SerializeField] private TextMeshProUGUI progressText;
        [SerializeField] private TextMeshProUGUI promptText;
        [SerializeField] private TextMeshProUGUI helperText;
        [SerializeField] private Button replaySoundButton;
        [SerializeField] private QuestionCardController[] questionCards;

        [SerializeField] private TextMeshProUGUI feedbackTitleText;
        [SerializeField] private TextMeshProUGUI feedbackBodyText;

        [SerializeField] private GameObject parentPopup;
        [SerializeField] private Button parentCloseButton;
        [SerializeField] private Button parentReplayButton;
        [SerializeField] private Button parentOtherGamesButton;
        [SerializeField] private Button parentHomeButton;

        private readonly AnimalSoundGameManager _gameManager = new AnimalSoundGameManager();
        private bool _sessionStarted;

        private void Awake()
        {
            startButton.onClick.AddListener(StartGameplay);
            replaySoundButton.onClick.AddListener(ReplayCurrentSound);

            resultController.ReplayButton.onClick.AddListener(() => Restart(true));
            resultController.OtherGamesButton.onClick.AddListener(SceneFlowManager.LoadMain);
            resultController.ParentHomeButton.onClick.AddListener(SceneFlowManager.LoadMain);

            parentCloseButton.onClick.AddListener(() => parentPopup.SetActive(false));
            parentReplayButton.onClick.AddListener(() => Restart(true));
            parentOtherGamesButton.onClick.AddListener(SceneFlowManager.LoadMain);
            parentHomeButton.onClick.AddListener(SceneFlowManager.LoadMain);
        }

        private void Start()
        {
            AppBootstrap.EnsureRuntime();
            SetupStartScreen();
        }

        private void SetupStartScreen()
        {
            var game = GameCatalogService.GetById(SessionContext.SelectedGameId);
            startTitleText.text = game.title;
            startBodyText.text = "루루와 함께 소리를 듣고 같은 동물을 골라보세요. 부모가 먼저 고르고, 아이가 즐겁게 하고, 다시 부모가 확인하는 흐름으로 구성했어요.";
            startPanel.SetActive(true);
            questionPanel.SetActive(false);
            feedbackPanel.SetActive(false);
            parentPopup.SetActive(false);
            resultController.Hide();
            StartCoroutine(AutoStartDelay());
        }

        private IEnumerator AutoStartDelay()
        {
            yield return new WaitForSeconds(2f);
            if (!_sessionStarted)
            {
                StartGameplay();
            }
        }

        private void StartGameplay()
        {
            if (_sessionStarted)
            {
                return;
            }

            _sessionStarted = true;
            _gameManager.StartSession(SessionContext.SelectedGameId, false);
            startPanel.SetActive(false);
            questionPanel.SetActive(true);
            feedbackPanel.SetActive(false);
            resultController.Hide();
            LoadQuestion();
        }

        private void Restart(bool replayed)
        {
            StopAllCoroutines();
            _sessionStarted = true;
            parentPopup.SetActive(false);
            resultController.Hide();
            feedbackPanel.SetActive(false);
            questionPanel.SetActive(true);
            startPanel.SetActive(false);
            _gameManager.StartSession(SessionContext.SelectedGameId, replayed);
            LoadQuestion();
        }

        private void LoadQuestion()
        {
            var question = _gameManager.GetCurrentQuestion();
            if (question == null)
            {
                return;
            }

            progressText.text = $"{_gameManager.CurrentQuestionNumber}/{_gameManager.TotalQuestions}";
            promptText.text = question.prompt;
            helperText.text = "소리를 다시 들어보고 동물을 골라주세요.";

            for (int i = 0; i < questionCards.Length; i++)
            {
                if (i < question.optionIds.Length)
                {
                    string answerId = question.optionIds[i];
                    questionCards[i].gameObject.SetActive(true);
                    questionCards[i].Setup(answerId, AnimalSoundGameManager.GetAnimalLabel(answerId), OnAnswerSelected);
                    questionCards[i].SetInteractable(true);
                }
                else
                {
                    questionCards[i].gameObject.SetActive(false);
                }
            }

            ReplayCurrentSound();
        }

        private void ReplayCurrentSound()
        {
            var question = _gameManager.GetCurrentQuestion();
            AudioManager.Ensure().PlaySfx(_gameManager.LoadQuestionClip(question));
        }

        private void OnAnswerSelected(string answerId)
        {
            foreach (var card in questionCards)
            {
                card.SetInteractable(false);
            }

            var result = _gameManager.SubmitAnswer(answerId);
            if (result.isCorrect)
            {
                HighlightCard(answerId, true);
                StartCoroutine(HandleCorrectFlow(result));
                return;
            }

            HighlightCard(answerId, false);
            StartCoroutine(HandleWrongFlow(result));
        }

        private void HighlightCard(string answerId, bool correct)
        {
            foreach (var card in questionCards)
            {
                if (card.AnswerId != answerId)
                {
                    card.SetNeutral();
                    continue;
                }

                if (correct)
                {
                    card.SetCorrect();
                }
                else
                {
                    card.SetSoftRetry();
                }
            }
        }

        private IEnumerator HandleCorrectFlow(AnimalSoundGameManager.AnswerResult result)
        {
            feedbackPanel.SetActive(true);
            feedbackTitleText.text = "잘했어요!";
            feedbackBodyText.text = "루루가 반갑게 박수치고 있어요. 바로 다음 문제로 갈게요.";
            yield return new WaitForSeconds(0.9f);
            feedbackPanel.SetActive(false);

            if (result.sessionCompleted)
            {
                LocalSaveManager.AddPlaySession(result.completedSession);
                questionPanel.SetActive(false);
                resultController.Show(result.completedSession);
                yield break;
            }

            foreach (var card in questionCards)
            {
                card.SetNeutral();
            }

            LoadQuestion();
        }

        private IEnumerator HandleWrongFlow(AnimalSoundGameManager.AnswerResult result)
        {
            feedbackPanel.SetActive(true);
            feedbackTitleText.text = "다시 한번 들어볼까요?";
            feedbackBodyText.text = "틀렸다는 말보다, 루루가 소리를 한 번 더 들려줄게요.";
            yield return new WaitForSeconds(0.8f);
            feedbackPanel.SetActive(false);
            ReplayCurrentSound();
            foreach (var card in questionCards)
            {
                card.SetInteractable(true);
                if (card.AnswerId != _gameManager.GetCurrentQuestion().answerId)
                {
                    card.SetNeutral();
                }
            }
        }
    }
}

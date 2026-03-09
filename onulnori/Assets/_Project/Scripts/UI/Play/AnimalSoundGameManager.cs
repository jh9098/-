using System;
using System.Collections.Generic;
using OnulNori.Data;
using OnulNori.Services;
using UnityEngine;

namespace OnulNori.UI.Play
{
    public class AnimalSoundGameManager
    {
        public class AnswerResult
        {
            public bool isCorrect;
            public bool questionCompleted;
            public bool sessionCompleted;
            public AnimalQuestionModel nextQuestion;
            public PlaySessionModel completedSession;
        }

        private readonly List<AnimalQuestionModel> _questions = new List<AnimalQuestionModel>
        {
            new AnimalQuestionModel { questionId = "q1", answerId = "cat", prompt = "어떤 동물 소리일까요?", audioResourcePath = "Audio/AnimalSounds/cat", optionIds = new []{ "cat", "dog", "cow" } },
            new AnimalQuestionModel { questionId = "q2", answerId = "dog", prompt = "다시 들어보고 고를까요?", audioResourcePath = "Audio/AnimalSounds/dog", optionIds = new []{ "dog", "sheep", "cat" } },
            new AnimalQuestionModel { questionId = "q3", answerId = "cow", prompt = "이번에는 조금 다른 소리예요", audioResourcePath = "Audio/AnimalSounds/cow", optionIds = new []{ "cow", "dog", "sheep" } },
            new AnimalQuestionModel { questionId = "q4", answerId = "sheep", prompt = "마지막 문제예요", audioResourcePath = "Audio/AnimalSounds/sheep", optionIds = new []{ "sheep", "cat", "cow" } }
        };

        private DateTime _startedAt;
        private int _currentIndex;
        private int _correctFirstTry;
        private int _totalTapCount;
        private bool _replayed;
        private bool _currentQuestionHadMistake;
        private string _gameId = "animal_sound_001";

        public void StartSession(string gameId, bool replayed)
        {
            _gameId = string.IsNullOrWhiteSpace(gameId) ? "animal_sound_001" : gameId;
            _replayed = replayed;
            _startedAt = DateTime.Now;
            _currentIndex = 0;
            _correctFirstTry = 0;
            _totalTapCount = 0;
            _currentQuestionHadMistake = false;
        }

        public int TotalQuestions => _questions.Count;
        public int CurrentQuestionNumber => _currentIndex + 1;

        public AnimalQuestionModel GetCurrentQuestion()
        {
            if (_currentIndex < 0 || _currentIndex >= _questions.Count)
            {
                return null;
            }
            return _questions[_currentIndex];
        }

        public AnswerResult SubmitAnswer(string answerId)
        {
            _totalTapCount += 1;
            var current = GetCurrentQuestion();
            if (current == null)
            {
                return new AnswerResult { isCorrect = false };
            }

            bool correct = current.answerId == answerId;
            if (correct)
            {
                if (!_currentQuestionHadMistake)
                {
                    _correctFirstTry += 1;
                }

                _currentIndex += 1;
                _currentQuestionHadMistake = false;
                bool completed = _currentIndex >= _questions.Count;
                return new AnswerResult
                {
                    isCorrect = true,
                    questionCompleted = true,
                    sessionCompleted = completed,
                    nextQuestion = completed ? null : GetCurrentQuestion(),
                    completedSession = completed ? BuildSession() : null
                };
            }

            _currentQuestionHadMistake = true;
            return new AnswerResult
            {
                isCorrect = false,
                questionCompleted = false,
                sessionCompleted = false,
                nextQuestion = current,
                completedSession = null
            };
        }

        public AudioClip LoadQuestionClip(AnimalQuestionModel question)
        {
            if (question == null || string.IsNullOrWhiteSpace(question.audioResourcePath))
            {
                return null;
            }
            return Resources.Load<AudioClip>(question.audioResourcePath);
        }

        public static string GetAnimalLabel(string answerId)
        {
            return answerId switch
            {
                "cat" => "고양이",
                "dog" => "강아지",
                "cow" => "소",
                "sheep" => "양",
                _ => answerId
            };
        }

        private PlaySessionModel BuildSession()
        {
            return new PlaySessionModel
            {
                gameId = _gameId,
                playedAt = DateTime.Now.ToString("s"),
                completed = true,
                totalQuestions = _questions.Count,
                correctFirstTry = _correctFirstTry,
                totalTapCount = _totalTapCount,
                playSeconds = (float)(DateTime.Now - _startedAt).TotalSeconds,
                replayed = _replayed
            };
        }
    }
}

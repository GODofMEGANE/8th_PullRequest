using System;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/QuestionsLoader")]
public class QuestionsLoader : ScriptableObject
{
    public QuestionsData[] questions;

    [Serializable]
    public class QuestionsData {
        public string title;
        public int difficulty;
        public CorrectQuestionData[] correct;
        public IncorrectQuestionData[] incorrect;
    }

    [Serializable]
    public class CorrectQuestionData {
        public string path;
    }

    [Serializable]
    public class IncorrectQuestionData {
        public string path;
        public string reason;
    }

    [Serializable]
    public struct Question {
        public bool isCorrect;
        public string title;
        public string code;
        public string incorrectReason;
    }

    const float CORRECT_PROBABILITY = 0.6f;

    public void LoadFromJson() {
        TextAsset jsonText = Resources.Load<TextAsset>("questions");
        if (jsonText == null) {
            Debug.LogError("questions.json is not found!");
            return;
        }
        JsonUtility.FromJsonOverwrite(jsonText.text, this);
    }

    public Question LotteryQuestion(int targetDifficulty) {
        int questionIndex = UnityEngine.Random.Range(0, this.questions.Where(e => e.difficulty == targetDifficulty).ToList().Count());
        var targetQuestion = this.questions.Where(e => e.difficulty == targetDifficulty).ToList()[questionIndex];
        bool correct = UnityEngine.Random.Range(0f, 1f) <= CORRECT_PROBABILITY;

        if (correct) {
            if (targetQuestion.correct.Length <= 0) {
                Debug.LogError($"Failed to read a file in {targetDifficulty}/T");
                return new();
            }
            int rnd = UnityEngine.Random.Range(0, targetQuestion.correct.Length);
            TextAsset question = Resources.Load<TextAsset>(targetQuestion.correct[rnd].path);
            if (question == null) {
                Debug.LogError($"Failed to read a file \"{targetQuestion.correct[rnd].path}\"");
                return new();
            }
            return new() { title = targetQuestion.title, isCorrect = true, code = question.text };
        }
        else {
            if (targetQuestion.incorrect.Length <= 0) {
                Debug.LogError($"Failed to read a file in {targetDifficulty}/F");
                return new();
            }
            int rnd = UnityEngine.Random.Range(0, targetQuestion.incorrect.Length);
            TextAsset question = Resources.Load<TextAsset>(targetQuestion.incorrect[rnd].path);
            if (question == null) {
                Debug.LogError($"Failed to read a file \"{targetQuestion.incorrect[rnd].path}\"");
                return new();
            }
            return new() { title = targetQuestion.title, isCorrect = false, code = question.text, incorrectReason = targetQuestion.incorrect[rnd].reason };
        }
    }
}
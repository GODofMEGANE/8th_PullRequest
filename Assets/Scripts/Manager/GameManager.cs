using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    const float CORRECT_SCORE = 0.15f;
    const float INCORRECT_SCORE = 0.25f;
    [SerializeField] private StageManager stageManager;
    [SerializeField] private ProgressView progressView;
    float score = 0;
    void Start(){
        UniTask.Void(async () => {
            DataManager.ResetTimer();
            while (score < 1f) {
                int difficulty = (score >= 0.85f) ? 2 : (score >= 0.4f) ? 1 : 0;
                bool isCorrect = await stageManager.OnStartStage(difficulty);
                if (isCorrect) {
                    score = Math.Min(score + CORRECT_SCORE, 1f);
                    DataManager.correctCount++;
                }
                else {
                    score = Math.Max(score - INCORRECT_SCORE, 0f);
                    DataManager.incorrectCount++;
                }
                progressView.SetValue(score);
                await UniTask.Delay(1000);
            }
            SceneManager.LoadScene("ResultScene");
        });
    }
}

using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class StageManager : MonoBehaviour {
    [SerializeField] private QuestionsLoader questionsLoader;

    [SerializeField] private CodeView codeView;
    [SerializeField] private Button approveButton;
    [SerializeField] private Button rejectButton;
    [SerializeField] private ErrorView errorView;
    [SerializeField] private AnswerEffView answerEffView;

    CancellationTokenSource source = new();

    int selectedAnswer = 0;

    private void Awake() {
        questionsLoader.LoadFromJson();
        approveButton.onClick.AddListener(() => { selectedAnswer = 1; });
        rejectButton.onClick.AddListener(() => { selectedAnswer = 2; });
    }

    public async UniTask<bool> OnStartStage(int difficulty = 0) {
        approveButton.interactable = false;
        rejectButton.interactable = false;
        selectedAnswer = 0;
        QuestionsLoader.Question question = questionsLoader.LotteryQuestion(difficulty);
        await codeView.SetText(question.code, question.title);
        approveButton.interactable = true;
        rejectButton.interactable = true;
        await UniTask.WaitUntil(() => selectedAnswer != 0);
        if ((selectedAnswer == 1 && question.isCorrect) || (selectedAnswer == 2 && !question.isCorrect)) {
            answerEffView.OnAnswer(true);
            return true;
        }
        else {
            CancellationHelper.Cancel(ref source);
            await UniTask.WaitUntil(() => !errorView.isPlaying);
            errorView.ShowError(!question.isCorrect ? question.incorrectReason : "正しいプログラムです", source.Token).Forget();
            answerEffView.OnAnswer(false);
            return false;
        }
    }
}

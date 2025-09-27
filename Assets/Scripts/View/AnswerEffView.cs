using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class AnswerEffView : MonoBehaviour {
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] Image image;

    void Start() {
        canvasGroup.alpha = 0f;
    }

    public void OnAnswer(bool isCorrect) {
        image.color = (isCorrect) ? new Color(0, 255, 0) : new Color(255, 0, 0);
        DOVirtual.Float(0.2f, 0f, 2f, (float a) => {
            canvasGroup.alpha = a;
        });
    }
}

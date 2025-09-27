using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class ErrorView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private RectTransform popup;
    [SerializeField] private CanvasGroup canvasGroup;
    
    Vector2 startPos = new(400, 0);
    Vector2 endPos = new(0, 0);
    public bool isPlaying { get; private set; } = false;
    public async UniTask ShowError(string error, CancellationToken token) {
        isPlaying = true;
        gameObject.SetActive(true);
        text.text = $"ERROR:\n{error}";
        popup.anchoredPosition = startPos;
        canvasGroup.alpha = 1f;

        popup.DOAnchorPos(endPos, 1f).SetEase(Ease.OutBack);
        try {
            await UniTask.Delay(3000, cancellationToken: token);
            await canvasGroup.DOFade(0f, 1f).AsyncWaitForCompletion();
        }
        finally {
            gameObject.SetActive(false);
            isPlaying = false;
        }
    }
}

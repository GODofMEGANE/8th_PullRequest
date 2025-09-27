using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

public class CodeView : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI code;
    [SerializeField] private TextMeshProUGUI title;

    public async UniTask SetText(string setText, string setTitle) {
        code.maxVisibleCharacters = 0;
        title.text = setTitle;
        code.text = setText;
        for (int i = 0; i < setText.Length + 1; i++) {
            code.maxVisibleCharacters = i;
            await UniTask.Delay(10);
        }
    }
}

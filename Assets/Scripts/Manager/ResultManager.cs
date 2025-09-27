using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultManager : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private TextMeshProUGUI time;
    [SerializeField] private TextMeshProUGUI correct;
    [SerializeField] private TextMeshProUGUI incorrect;
    void Start(){
        time.text = $"Clear Time: {DataManager.GetTimer():F2}s";
        correct.text = $"Correct: {DataManager.correctCount}";
        incorrect.text = $"Incorrect: {DataManager.incorrectCount}";
        startButton.onClick.AddListener(() => SceneManager.LoadScene("TitleScene"));
    }

    void Update(){
        
    }
}

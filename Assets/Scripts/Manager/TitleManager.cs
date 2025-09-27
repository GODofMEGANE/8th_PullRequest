using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private Button startButton;
    void Start(){
        startButton.onClick.AddListener(() => SceneManager.LoadScene("GameScene"));
    }

    void Update(){
        
    }
}

using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ProgressView : MonoBehaviour {
    [SerializeField] private Slider slider;
    public void SetValue(float value) {
        slider.DOValue(value, 1f);
    }
}

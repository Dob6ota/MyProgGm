using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private Health _health;

    private void OnEnable()
    {
        if (_health != null)
            _health.OnHealthChanged += UpdateBar;
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.OnHealthChanged -= UpdateBar;
    }

    private void UpdateBar(float current, float max)
    {
        if (_slider == null) return;

        _slider.maxValue = max;
        _slider.value = current;
    }
}
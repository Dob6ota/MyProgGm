using UnityEngine;
using TMPro;

public class BaseHealthUI : MonoBehaviour
{
    [SerializeField] private Health _baseHealth;
    [SerializeField] private TMP_Text _text;

    private void OnEnable()
    {
        _baseHealth.OnHealthChanged += UpdateText;
    }

    private void OnDisable()
    {
        _baseHealth.OnHealthChanged -= UpdateText;
    }

    private void Start()
    {
        UpdateText(200, 200);
    }

    private void UpdateText(float current, float max)
    {
        _text.text = "База: " + current + " / " + max;
    }
}
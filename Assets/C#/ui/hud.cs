using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class hud : MonoBehaviour
{
    [Header("Battery")]
    [SerializeField] private Slider batterySlider;
    [SerializeField] private TMP_Text batteryText;
    [SerializeField] private Image batteryFill;

    [Header("Cargo Integrity")]
    [SerializeField] private Slider integritySlider;
    [SerializeField] private TMP_Text integrityText;

    [Header("Stars")]
    [SerializeField] private Image[] stars;

    public void UpdateBattery(float current, float max, bool isLow)
    {
        float remaining = Mathf.Clamp(current, 0f, Mathf.Max(0f, max));

        if (batterySlider)
            batterySlider.normalizedValue = max > 0f ? remaining / max : 0f;
        if (batteryText)
            batteryText.text = $"{Mathf.CeilToInt(remaining)}s";
        if (batteryFill)
            batteryFill.color = isLow ? Color.red : Color.cyan;
    }

    public void UpdateIntegrity(float percent)
    {
        float value = Mathf.Clamp(percent, 0f, 100f);

        if (integritySlider)
            integritySlider.normalizedValue = value / 100f;
        if (integrityText)
            integrityText.text = $"{Mathf.RoundToInt(value)}%";
    }

    public void UpdateStars(int count)
    {
        if (stars == null) return;

        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i])
                stars[i].color = i < count ? Color.yellow : Color.gray;
        }
    }
}

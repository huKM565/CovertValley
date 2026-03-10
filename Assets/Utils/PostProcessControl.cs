using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PostProcessControl : MonoBehaviour
{
    [Header("Volume Settings")]
    public Volume globalVolume;
    
    [Header("UI Scrollbars")]
    public Scrollbar contrastScrollbar;
    public Scrollbar saturationScrollbar;

    private ColorAdjustments colorAdjustments;

    private const string ContrastKey = "Settings_Contrast";
    private const string SaturationKey = "Settings_Saturation";

    // Диапазон значений для эффектов (от -100 до 100)
    private const float MinValue = -100f;
    private const float MaxValue = 100f;

    void Start()
    {
        if (globalVolume.profile.TryGet(out colorAdjustments))
        {
            // Загружаем сохраненные значения или берем текущие из профиля
            float savedContrast = PlayerPrefs.GetFloat(ContrastKey, colorAdjustments.contrast.value);
            float savedSaturation = PlayerPrefs.GetFloat(SaturationKey, colorAdjustments.saturation.value);

            // Применяем значения к эффекту
            colorAdjustments.contrast.value = savedContrast;
            colorAdjustments.saturation.value = savedSaturation;

            // Настраиваем Scrollbar контраста
            if (contrastScrollbar != null)
            {
                // Переводим значение (-100...100) в диапазон (0...1) для Scrollbar
                contrastScrollbar.value = Mathf.InverseLerp(MinValue, MaxValue, savedContrast);
                contrastScrollbar.onValueChanged.AddListener(OnContrastChanged);
            }

            // Настраиваем Scrollbar насыщенности
            if (saturationScrollbar != null)
            {
                saturationScrollbar.value = Mathf.InverseLerp(MinValue, MaxValue, savedSaturation);
                saturationScrollbar.onValueChanged.AddListener(OnSaturationChanged);
            }
        }
        else
        {
            Debug.LogError("Color Adjustments не найден в профиле Volume!");
        }
    }

    private void OnContrastChanged(float scrollValue)
    {
        if (colorAdjustments != null)
        {
            // Переводим (0...1) обратно в (-100...100)
            float actualValue = Mathf.Lerp(MinValue, MaxValue, scrollValue);
            colorAdjustments.contrast.value = actualValue;
            PlayerPrefs.SetFloat(ContrastKey, actualValue);
        }
    }

    private void OnSaturationChanged(float scrollValue)
    {
        if (colorAdjustments != null)
        {
            float actualValue = Mathf.Lerp(MinValue, MaxValue, scrollValue);
            colorAdjustments.saturation.value = actualValue;
            PlayerPrefs.SetFloat(SaturationKey, actualValue);
        }
    }

    void OnDestroy()
    {
        PlayerPrefs.Save();
        
        if (contrastScrollbar != null) contrastScrollbar.onValueChanged.RemoveListener(OnContrastChanged);
        if (saturationScrollbar != null) saturationScrollbar.onValueChanged.RemoveListener(OnSaturationChanged);
    }
}

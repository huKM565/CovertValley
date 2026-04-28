using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Lever : MonoBehaviour
{
    [Header("Components")]
    public SpriteRenderer leverRenderer;
    public GameObject hintObject;

    [Header("Sprites")]
    public Sprite upSprite;
    public Sprite downSprite;

    [Header("Settings")]
    public float returnDelay = 25.0f; // Через сколько секунд свет включится обратно

    private bool _isUp = true;
    private bool _playerInRange = false;
    private bool _isProcessing = false; // Блокировка повторного нажатия во время таймера

    void Update()
    {
        // Нажимаем только если игрок рядом, рычаг вверху и мы не в процессе ожидания
        if (_playerInRange && Input.GetKeyDown(KeyCode.E) && _isUp && !_isProcessing)
        {
            ToggleAndTimer();
        }
    }

    private void ToggleAndTimer()
    {
        StartCoroutine(LeverRoutine());
    }

    private IEnumerator LeverRoutine()
    {
        _isProcessing = true;
        
        // 1. СРАЗУ ВЫКЛЮЧАЕМ
        _isUp = false;
        UpdateVisualsAndLights(false); // Свет выключен
        
        // 2. ЖДЕМ
        yield return new WaitForSeconds(returnDelay);

        // 3. ВКЛЮЧАЕМ ОБРАТНО
        _isUp = true;
        UpdateVisualsAndLights(true); // Свет включен
        
        _isProcessing = false;
    }

    private void UpdateVisualsAndLights(bool lightState)
    {
        // Меняем спрайт рычага
        leverRenderer.sprite = _isUp ? upSprite : downSprite;

        // Управляем подсказкой: показываем только если рычаг вернулся и игрок рядом
        if (hintObject != null)
        {
            hintObject.SetActive(_playerInRange && _isUp);
        }

        // Ищем все лампы и передаем им новое состояние
        var allLights = Object.FindObjectsByType<LightableObject>(FindObjectsSortMode.None);
        foreach (var lightableObject in allLights)
        {
            if (lightableObject != null)
            {
                lightableObject.IsActive = lightState;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = true;
            // Показываем подсказку только если рычаг в исходном (верхнем) положении
            if (_isUp && !_isProcessing) hintObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = false;
            if (hintObject != null) hintObject.SetActive(false);
        }
    }
}
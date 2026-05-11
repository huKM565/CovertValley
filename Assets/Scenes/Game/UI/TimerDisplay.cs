using UnityEngine;
using TMPro;

public class TimerDisplay : MonoBehaviour
{
    public TextMeshProUGUI label;

    private NextLevel _nextLevel;

    private void Start()
    {
        _nextLevel = FindObjectOfType<NextLevel>();
    }

    private void Update()
    {
        if (_nextLevel == null) return;

        float remaining = Mathf.Max(_nextLevel.timeLimit - Time.timeSinceLevelLoad, 0f);
        label.text = "Таймер: " + System.TimeSpan.FromSeconds(remaining).ToString(@"mm\:ss");
        label.color = remaining <= 10f ? Color.red : Color.white;
    }
}

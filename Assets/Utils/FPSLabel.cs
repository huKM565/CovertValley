using UnityEngine;

public class FPSLabel : MonoBehaviour
{
    private float FPS;
    private int framesCount;
    private float timeToFPSCalc = 1.0f;

    void Update()
    {
        framesCount++; // Плюсуем каждый кадр
        timeToFPSCalc += Time.deltaTime;

        if (timeToFPSCalc >= 1.0f) // Когда прошла секунда
        {
            FPS = framesCount / timeToFPSCalc; // Количество кадров делим на время
            framesCount = 0;
            timeToFPSCalc = 0;
        }
    }
    
    void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 15;
        style.normal.textColor = Color.yellow;

        GUI.Label(new Rect(10, 10, 100, 25), "FPS: " + (int)FPS, style);
    }
}

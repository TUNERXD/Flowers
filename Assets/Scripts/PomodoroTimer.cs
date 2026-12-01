using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PomodoroTimer : MonoBehaviour
{

    public TMP_Text timerText;
    public Button button;
    [SerializeField] private float startTime = 25f;
    private float remainingTime;
    private bool isRunning = false;

    void Awake()
    {
        remainingTime = startTime * 60;
    }

    void Update()
    {
        if (!isRunning) return;
        if (remainingTime < 0)
        {
            remainingTime = 0;
            isRunning = false;
        }
        remainingTime -= Time.deltaTime;
        UpdateText();

    }

    public void OnButtonClick()
    {
        if (isRunning || remainingTime <= 0)
        {
            ResetTimer();
        }
        else
        {
            StartTimer();
        }
        UpdateText();
    }

    private void StartTimer()
    {
        remainingTime = startTime * 60;
        isRunning = true;
        button.GetComponentInChildren<TMP_Text>().text = "Reset";
    }

    private void ResetTimer()
    {
        remainingTime = startTime * 60;
        isRunning = false;
        button.GetComponentInChildren<TMP_Text>().text = "Start";
    }

    private void UpdateText()
    {
        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PomodoroTimer : MonoBehaviour
{

    private enum TimerPhase
    {
        PomodoroReady = 0,
        Pomodoro = 1,
        BreakReady = 2,
        Break = 3,
    }
    public TMP_Text timerText;
    public Button button;

    [SerializeField] private float pomodoroTime = 25f;
    [SerializeField] private float breakTime = 5f;

    private TimerPhase timerPhase = TimerPhase.PomodoroReady;

    private float remainingTime;

    void Awake()
    {
        remainingTime = pomodoroTime * 60;
    }

    void Update()
    {
        if (timerPhase == TimerPhase.PomodoroReady || timerPhase == TimerPhase.BreakReady ) return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            if (timerPhase == TimerPhase.Pomodoro)
            {
                timerPhase = TimerPhase.BreakReady;
                remainingTime = breakTime * 60;
                button.GetComponentInChildren<TMP_Text>().text = "Start Break";
            }
            else
            {
                timerPhase = TimerPhase.PomodoroReady;
                remainingTime = pomodoroTime * 60;
                button.GetComponentInChildren<TMP_Text>().text = "Start";
            }

        }
        UpdateText();

    }

    public void OnButtonClick()
    {
        switch (timerPhase)
        {
            case TimerPhase.PomodoroReady:
                StartTimer();
                break;
            case TimerPhase.Pomodoro:
                ResetTimer();
                break;
            case TimerPhase.BreakReady:
                StartBreak();
                break;
            case TimerPhase.Break:
                SkipBreak();
                break;
        }
        UpdateText();
    }

    private void StartTimer()
    {
        remainingTime = pomodoroTime * 60;
        timerPhase = TimerPhase.Pomodoro;
        button.GetComponentInChildren<TMP_Text>().text = "Reset";
    }

    private void ResetTimer()
    {
        remainingTime = pomodoroTime * 60;
        timerPhase = TimerPhase.PomodoroReady;
        button.GetComponentInChildren<TMP_Text>().text = "Start";
    }

    private void StartBreak()
    {
        remainingTime = breakTime * 60;
        timerPhase = TimerPhase.Break;
        button.GetComponentInChildren<TMP_Text>().text = "Skip";
    }

    private void SkipBreak()
    {
        remainingTime = pomodoroTime * 60;
        timerPhase = TimerPhase.PomodoroReady;
        button.GetComponentInChildren<TMP_Text>().text = "Start";
    }

    private void UpdateText()
    {
        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

}

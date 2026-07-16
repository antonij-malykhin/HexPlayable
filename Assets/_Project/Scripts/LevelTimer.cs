using System;
using UnityEngine;

public sealed class LevelTimer : MonoBehaviour
{
    [SerializeField] private float durationSeconds = 60f;

    public event Action<float, float> TimerTick;
    public event Action TimerCompleted;

    public float DurationSeconds => Mathf.Max(1f, durationSeconds);
    public float RemainingSeconds { get; private set; }
    public bool IsRunning { get; private set; }

    private bool completed;

    public void Initialize(float duration)
    {
        durationSeconds = Mathf.Max(1f, duration);
        ResetTimer();
    }

    public void StartTimer()
    {
        if (completed)
        {
            return;
        }

        IsRunning = true;
        RaiseTick();
    }

    public void StopTimer()
    {
        IsRunning = false;
    }

    public void ResetTimer()
    {
        completed = false;
        IsRunning = false;
        RemainingSeconds = DurationSeconds;
        RaiseTick();
    }

    private void Update()
    {
        if (!IsRunning || completed)
        {
            return;
        }

        RemainingSeconds = Mathf.Max(0f, RemainingSeconds - Time.deltaTime);
        RaiseTick();

        if (RemainingSeconds > 0f)
        {
            return;
        }

        completed = true;
        IsRunning = false;
        TimerCompleted?.Invoke();
    }

    private void RaiseTick()
    {
        float normalized = DurationSeconds <= 0f ? 0f : Mathf.Clamp01(RemainingSeconds / DurationSeconds);
        TimerTick?.Invoke(normalized, RemainingSeconds);
    }
}
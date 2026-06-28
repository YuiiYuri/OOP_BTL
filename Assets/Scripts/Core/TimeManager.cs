using UnityEngine;

public class TimeManager
{
    private float timeCounter;

    public int Day { get; private set; } = 1;
    public int Hour { get; private set; } = 6;
    public int Minute { get; private set; } = 0;

    public float TimeScale { get; set; } = 60f;

    public void Tick()
    {
        timeCounter += Time.deltaTime * TimeScale;

        while (timeCounter >= 60f)
        {
            timeCounter -= 60f;
            Minute++;

            if (Minute >= 60)
            {
                Minute = 0;
                Hour++;

                if (Hour >= 24)
                {
                    Hour = 0;
                    Day++;
                }
            }
        }
    }

    public string GetTimeText()
    {
        return $"Day {Day} - {Hour:00}:{Minute:00}";
    }
}
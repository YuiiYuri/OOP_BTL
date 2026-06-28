public class SeasonManager
{
    private readonly int daysPerSeason;

    public Season CurrentSeason { get; private set; } = Season.Spring;

    public SeasonManager(int daysPerSeason = 5)
    {
        this.daysPerSeason = daysPerSeason;
    }

    public void Tick(TimeManager timeManager)
    {
        int seasonIndex = ((timeManager.Day - 1) / daysPerSeason) % 4;

        CurrentSeason = seasonIndex switch
        {
            0 => Season.Spring,
            1 => Season.Summer,
            2 => Season.Autumn,
            _ => Season.Winter
        };
    }

    public float GetGrassGrowthMultiplier()
    {
        return CurrentSeason switch
        {
            Season.Spring => 1.5f,
            Season.Summer => 1.2f,
            Season.Autumn => 0.8f,
            Season.Winter => 0.3f,
            _ => 1f
        };
    }
}
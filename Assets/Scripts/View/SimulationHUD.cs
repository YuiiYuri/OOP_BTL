using TMPro;
using UnityEngine;

public class SimulationHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text infoText;

    public void UpdateInfo(
        EntityManager entityManager,
        TimeManager timeManager,
        SeasonManager seasonManager
    )
    {
        if (infoText == null || entityManager == null)
        {
            return;
        }

        int grass = 0;
        int fruitTree = 0;
        int rabbit = 0;
        int deer = 0;
        int duck = 0;
        int fish = 0;
        int elephant = 0;
        int wolf = 0;
        int tiger = 0;
        int hunter = 0;

        int wander = 0;
        int eat = 0;
        int escape = 0;
        int chase = 0;
        int attack = 0;
        int reproduce = 0;

        foreach (Entity entity in entityManager.Entities)
        {
            if (entity is Grass) grass++;
            else if (entity is FruitTree) fruitTree++;
            else if (entity is Rabbit) rabbit++;
            else if (entity is Deer) deer++;
            else if (entity is Duck) duck++;
            else if (entity is Fish) fish++;
            else if (entity is Elephant) elephant++;
            else if (entity is Wolf) wolf++;
            else if (entity is Tiger) tiger++;
            else if (entity is Hunter) hunter++;

            if (entity is Animal animal)
            {
                switch (animal.CurrentState)
                {
                    case AnimalState.Wander:
                        wander++;
                        break;
                    case AnimalState.Eat:
                        eat++;
                        break;
                    case AnimalState.Escape:
                        escape++;
                        break;
                    case AnimalState.Chase:
                        chase++;
                        break;
                    case AnimalState.Attack:
                        attack++;
                        break;
                    case AnimalState.Reproduce:
                        reproduce++;
                        break;
                }
            }
        }

        string timeText = timeManager != null ? timeManager.GetTimeText() : "";
        string seasonText = seasonManager != null ? seasonManager.CurrentSeason.ToString() : "";

        infoText.text =
            $"Wild-Life Eco Simulation\n" +
            $"{timeText}\n" +
            $"Season: {seasonText}\n\n" +
            $"Grass: {grass}\n" +
            $"FruitTree: {fruitTree}\n" +
            $"Rabbit: {rabbit}\n" +
            $"Deer: {deer}\n" +
            $"Duck: {duck}\n" +
            $"Fish: {fish}\n" +
            $"Elephant: {elephant}\n" +
            $"Wolf: {wolf}\n" +
            $"Tiger: {tiger}\n" +
            $"Hunter: {hunter}\n\n" +
            $"Wander: {wander}\n" +
            $"Eat: {eat}\n" +
            $"Escape: {escape}\n" +
            $"Chase: {chase}\n" +
            $"Attack: {attack}\n" +
            $"Reproduce: {reproduce}";
    }
}
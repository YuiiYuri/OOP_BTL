public class Cell
{
    public Position Position { get; private set; }
    public TerrainType TerrainType { get; private set; }
    public RegionType RegionType { get; private set; }

    public Plant Plant { get; set; }
    public Animal Animal { get; set; }
    public Obstacle Obstacle { get; set; }

    public bool HasPlant => Plant != null;
    public bool HasAnimal => Animal != null;
    public bool HasObstacle => Obstacle != null;

    public bool IsWalkable
    {
        get
        {
            return TerrainType != TerrainType.Water
                && TerrainType != TerrainType.Mountain
                && Obstacle == null;
        }
    }

    public Cell(Position position, TerrainType terrainType, RegionType regionType)
    {
        Position = position;
        TerrainType = terrainType;
        RegionType = regionType;
    }
}
using UnityEngine;

[System.Serializable]
public struct Position
{
    public int X;
    public int Y;

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }

    public Vector3 ToWorldPosition()
    {
        return new Vector3(X, Y, 0);
    }

    public static int Distance(Position a, Position b)
    {
        return Mathf.Abs(a.X - b.X) + Mathf.Abs(a.Y - b.Y);
    }
}
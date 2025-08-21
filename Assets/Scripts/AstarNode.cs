using UnityEngine;

public class AstarNode
{
    [SerializeField] bool _isWall;
    [SerializeField] AstarNode _parentNode;
    [SerializeField] int x;
    [SerializeField] int y;
    [SerializeField] int g;
    [SerializeField] int h;

    public bool IsWall => _isWall;
    public AstarNode ParentNode
    {
        get => _parentNode;
        set => _parentNode = value;
    }

    public int X => x;
    public int Y => y;
    public int G
    {
        get => g;
        set => g = value;
    }
    public int H
    {
        get => h;
        set => h = value;
    }

    public int f => g + h;

    public AstarNode(bool b, int x, int y)
    {
        _isWall = b;
        this.x = x;
        this.y = y;
    }
}


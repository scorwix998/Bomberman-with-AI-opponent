using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Node
{
    public Node parent;

    public Vector3 position;
    public bool walkable;
    public bool destructible;
    public bool hasItem;
    public bool hasBomb = false;

    public int dangerCount = 0;
    public bool IsDangerous => dangerCount > 0;

    private int gCost;
    private int hCost;

    public Node(int _x, int _y, bool _walkable, bool _destructible)
    {
        walkable = _walkable;
        destructible = _destructible;
        position = new Vector3(_x, _y, 0);
        hasItem = false;
        hasBomb = false;
        dangerCount = 0;
    }

    public int FCost => gCost + hCost;
    public int GCost { get => gCost; set => gCost = value; }
    public int HCost { get => hCost; set => hCost = value; }
}
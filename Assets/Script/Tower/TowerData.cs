using UnityEngine;

[CreateAssetMenu(fileName = "TowerData", menuName = "TD/Tower Data")]

public class TowerData : ScriptableObject
{
    public bool placeOnPath;
    public string towerName;
    public string cost;
    [TextArea] public string description;   
    public Sprite icon;
    public GameObject prefab;               
}
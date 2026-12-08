using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelList", menuName = "TD/Level List")]
public class LevelList : ScriptableObject
{
    public List<LevelData> levels = new List<LevelData>();
}
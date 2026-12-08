using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemyGroup
{
    public GameObject enemyPrefab;
    public int count = 5;
    public float interval = 0.5f;
    public float delayBefore = 0f;
}

[System.Serializable]
public class Wave
{
    public enum IntroMode { Auto, ForceShow, Never }

    public string name = "Wave";
    [Tooltip("Thời gian chờ tối đa sau khi wave trước bắt đầu")]
    public float maxWaitTime = 30f;
    public IntroMode introMode = IntroMode.Auto;
    public List<EnemyGroup> groups = new List<EnemyGroup>();
}

[CreateAssetMenu(fileName = "Level", menuName = "TD/Level Data")]
public class LevelData : ScriptableObject
{
    public string levelName = "Level";
    public int startGold = 100;
    public int startLife = 10;

    [Tooltip("Tower được dùng ở level này. Để trống = dùng tất cả")]
    public List<TowerData> availableTowers = new List<TowerData>();

    public List<Wave> waves = new List<Wave>();
}
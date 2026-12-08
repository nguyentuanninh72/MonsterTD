using UnityEngine;
using FMODUnity;
[CreateAssetMenu(fileName = "SpellData", menuName = "TD/Spell Data")]
public class SpellData : ScriptableObject
{
    [Header("Âm thanh (FMOD)")]
    public EventReference JetPass;

    public int unlockLevel = 4;
    public string spellName = "Airstrike";
    public int cost = 100;
    public float cooldown = 75f;
    [TextArea] public string description;
    public Sprite icon;

    [Header("Hiệu ứng")]
    public GameObject airplanePrefab;
    public GameObject rocketPrefab;
    public int rocketCount = 3;
    public float radius = 2f;          
    public float damage = 50f;         
    public float landingSpread = 0f;   
}
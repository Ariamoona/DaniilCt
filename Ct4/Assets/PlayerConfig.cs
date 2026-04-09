using UnityEngine;

[CreateAssetMenu(menuName = "Config/Player")]
public class PlayerConfig : ScriptableObject
{
    public int MaxHP = 100;
    public int StartMedkits = 3;
    public int HealAmount = 20;

    public int LowHpThreshold = 25;
}

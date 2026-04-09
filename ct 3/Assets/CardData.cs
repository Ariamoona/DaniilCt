using UnityEngine;

[CreateAssetMenu(menuName = "Reigns/Card")]
public class CardData : ScriptableObject
{
    public string Id;
    public string Description;

    public CardChoice LeftChoice;
    public CardChoice RightChoice;
}

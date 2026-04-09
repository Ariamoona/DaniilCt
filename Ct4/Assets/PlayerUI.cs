using UnityEngine;

public class PlayerView : MonoBehaviour
{
    [SerializeField] private Text hpText;
    [SerializeField] private Button healButton;
    [SerializeField] private GameObject warning;
    [SerializeField] private GameObject gameOver;

    public void Bind(PlayerModel model)
    {
        model.HP.Subscribe(hp =>
            hpText.text = $"HP: {hp}");

        model.CanHeal.Subscribe(can =>
            healButton.interactable = can);

        model.IsLowHP.Subscribe(low =>
            warning.SetActive(low));

        model.IsDead.Subscribe(dead =>
            gameOver.SetActive(dead));
    }
}

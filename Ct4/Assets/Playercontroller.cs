public class PlayerController
{
    private PlayerModel model;
    private PlayerConfig config;

    public PlayerController(PlayerModel model, PlayerConfig config)
    {
        this.model = model;
        this.config = config;
    }

    public void Heal()
    {
        if (!model.CanHeal.Value) return;

        model.Medkits.Value--;
        model.HP.Value = Math.Min(model.HP.Value + config.HealAmount, config.MaxHP);
    }

    public void TakeDamage(int dmg)
    {
        model.HP.Value -= dmg;
    }
}

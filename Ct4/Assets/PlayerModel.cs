using R3;

public class PlayerModel
{
    public ReactiveProperty<int> HP;
    public ReactiveProperty<int> Medkits;

    public ReadOnlyReactiveProperty<bool> CanHeal;
    public ReadOnlyReactiveProperty<bool> IsLowHP;
    public ReadOnlyReactiveProperty<bool> IsDead;

    public PlayerModel(PlayerConfig config)
    {
        HP = new ReactiveProperty<int>(config.MaxHP);
        Medkits = new ReactiveProperty<int>(3);

        var lowHpThreshold = config.MaxHP * config.LowHpThresholdPercent / 100;

        CanHeal = Medkits
            .CombineLatest(HP, (med, hp) => med > 0 && hp < config.MaxHP)
            .ToReadOnlyReactiveProperty();

        IsLowHP = HP
            .Select(hp => hp <= lowHpThreshold)
            .ToReadOnlyReactiveProperty();

        IsDead = HP
            .Select(hp => hp <= 0)
            .ToReadOnlyReactiveProperty();
    }
}

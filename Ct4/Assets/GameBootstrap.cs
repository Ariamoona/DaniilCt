using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    public PlayerConfig config;
    public PlayerUI ui;

    private PlayerModel _player;

    void Start()
    {
        _player = new PlayerModel(config);
        ui.Init(_player);
    }
}

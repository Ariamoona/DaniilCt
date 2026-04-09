using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Health player;
    public Health enemy;
    public GameObject resultPanel;

    void Update()
    {
        if (player.IsDead || enemy.IsDead)
        {
            resultPanel.SetActive(true);
            Time.timeScale = 0;
        }
    }
}

using UnityEngine;

public class GameSimulation : MonoBehaviour
{
    public static GameSimulation Instance;

    public IRng Rng;

    public Transform player; // 👈 добавь

    public float speed = 5f; // 👈 добавь

    void Awake()
    {
        Instance = this;
    }

    public void Init(IRng rng)
    {
        Rng = rng;
    }

    public void Move(Vector2 dir)
    {
        player.position += (Vector3)(dir * speed * Time.deltaTime);
    }

    public void Attack()
    {
        int dmg = Rng.Range(5, 15);
        Debug.Log($"Attack dmg: {dmg}");
    }

    public void Select(int id)
    {
        Debug.Log($"Select {id}");
    }
}

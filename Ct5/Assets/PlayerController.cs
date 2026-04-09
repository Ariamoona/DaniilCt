
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public BeatSystem beatSystem;
    public EnemyController enemy;

    public Health health;

    public int baseDamage = 10;
    public int perfectMultiplier = 2;

    private bool shieldActive;

    public void Attack()
    {
        bool onBeat = beatSystem.IsOnBeat();

        int damage = onBeat ? baseDamage * perfectMultiplier : baseDamage;

        if (!enemy.HasShield())
            enemy.health.TakeDamage(damage);

        Debug.Log(onBeat ? "Perfect Hit!" : "Normal Hit");
    }

    public void ActivateShield()
    {
        StartCoroutine(ShieldRoutine());
    }

    IEnumerator ShieldRoutine()
    {
        shieldActive = true;
        yield return new WaitForSeconds(1.5f);
        shieldActive = false;
    }

    public bool HasShield() => shieldActive;
}

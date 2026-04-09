using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public BeatSystem beatSystem;
    public Transform player;
    public Health health;

    private int lastBeat = -1;
    private bool shieldActive;

    void Update()
    {
        int beat = beatSystem.GetBeat();

        if (beat == lastBeat) return;
        lastBeat = beat;

        int patternBeat = beat % 4;

        switch (patternBeat)
        {
            case 0:
                Shoot();
                break;
            case 2:
                Shoot();
                break;
            case 3:
                ActivateShield();
                break;
        }
    }

    void Shoot()
    {
        if (shieldActive) return;

        player.GetComponent<Health>().TakeDamage(10);
        Debug.Log("Enemy Shoot");
    }

    void ActivateShield()
    {
        StartCoroutine(ShieldRoutine());
    }

    IEnumerator ShieldRoutine()
    {
        shieldActive = true;
        yield return new WaitForSeconds(0.5f);
        shieldActive = false;
    }

    public bool HasShield() => shieldActive;
}

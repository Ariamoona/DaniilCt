using System;
using UnityEngine;

public class TickSystem : MonoBehaviour
{
    public int TickRate = 50;
    public int CurrentTick { get; private set; }

    public event Action<int> OnTick;

    private float _tickInterval;
    private float _accumulator;

    void Awake()
    {
        _tickInterval = 1f / TickRate;
    }

    void Update()
    {
        _accumulator += Time.deltaTime;

        while (_accumulator >= _tickInterval)
        {
            _accumulator -= _tickInterval;

            CurrentTick++;
            OnTick?.Invoke(CurrentTick);
        }
    }
}

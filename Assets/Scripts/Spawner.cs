using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Enemy[] Enemies;
    public float TimerSpawn;
    private float CurTimer;
    // [] - Массив // 
    void Start()
    {
        CurTimer = TimerSpawn;
    }

    void Update()
    {
        CurTimer -= Time.deltaTime;
        if (CurTimer <= 0)
        {
            CurTimer = TimerSpawn;
            int PrefNumber = Random.Range(0, Enemies.Length);
            Instantiate(Enemies[PrefNumber]);
        }
    }
}

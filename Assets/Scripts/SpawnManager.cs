using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform spawnPoint;
    public ObstacleObjectPool pool; // ลากใส่ใน Inspector

    void Start()
    {
        InvokeRepeating(nameof(Spawn), 0, 2f);
    }

    void Spawn()
    {
        GameObject player = GameObject.Find("Player");
        bool isGameOver = player.GetComponent<PlayerController>().gameOver;
        
        if (isGameOver)
        {
            return;
        }

        // สุ่มเลข 0 ถึง 2 (เลข 3 คือตัวหยุด ไม่นับ)
        int randomType = Random.Range(0, 3);

        // ดึงของจาก Pool
        GameObject obstacle = pool.Acquire(randomType);
        
        if (obstacle != null)
        {
            obstacle.transform.position = spawnPoint.position;
            // ใช้ rotation เดิมของ prefab นั้นๆ
            obstacle.transform.rotation = obstacle.transform.rotation;
        }
    }
}
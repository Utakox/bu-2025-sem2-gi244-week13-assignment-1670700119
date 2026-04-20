using System.Collections.Generic;
using UnityEngine;

public class ObstacleObjectPool : MonoBehaviour
{
    public GameObject obstacleBarrelPrefab;
    public GameObject obstacleBarrierPrefab;
    public GameObject obstacleStoneWallPrefab;
    public int poolSize = 10;

    private List<GameObject> obstacleBarrelPool;
    private List<GameObject> obstacleBarrierPool;
    private List<GameObject> obstacleStoneWallPool;

    void Awake()
    {
        obstacleBarrelPool = new List<GameObject>();
        obstacleBarrierPool = new List<GameObject>();
        obstacleStoneWallPool = new List<GameObject>();

        // สร้าง Object รอไว้ใน Pool ตั้งแต่เริ่มเกม
        GeneratePool(obstacleBarrelPool, obstacleBarrelPrefab);
        GeneratePool(obstacleBarrierPool, obstacleBarrierPrefab);
        GeneratePool(obstacleStoneWallPool, obstacleStoneWallPrefab);
    }

    void GeneratePool(List<GameObject> pool, GameObject prefab)
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false);
            pool.Add(obj);
        }
    }

    public GameObject Acquire(int obstacleType)
    {
        List<GameObject> targetPool;
        GameObject targetPrefab;

        // เลือก Pool และ Prefab ตามตัวเลขที่ส่งมา (0, 1, 2)
        if (obstacleType == 0) {
            targetPool = obstacleBarrelPool;
            targetPrefab = obstacleBarrelPrefab;
        } else if (obstacleType == 1) {
            targetPool = obstacleBarrierPool;
            targetPrefab = obstacleBarrierPrefab;
        } else {
            targetPool = obstacleStoneWallPool;
            targetPrefab = obstacleStoneWallPrefab;
        }

        // ค้นหาตัวที่ว่างอยู่ใน Pool
        for (int i = 0; i < targetPool.Count; i++)
        {
            if (targetPool[i].activeInHierarchy == false)
            {
                targetPool[i].SetActive(true);
                return targetPool[i];
            }
        }

        // ถ้าวนหาแล้วไม่มีที่ว่าง (Pool เต็ม) ให้สร้างเพิ่ม 1 ตัว
        GameObject newObj = Instantiate(targetPrefab);
        targetPool.Add(newObj);
        return newObj;
    }

    public void Release(GameObject obstacle)
    {
        // การคืนค่า ทำแค่การปิด Object ไว้ เพื่อให้ Acquire มาเรียกใช้ต่อได้
        obstacle.SetActive(false);
    }
}
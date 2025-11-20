using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public GameObject objPrefab;
    private List<GameObject> objPool = new List<GameObject>();
    public int poolSize = 50;

    void Awake()
    {
        for (int i = 0; i < poolSize; i++)
        {
            objPool.Add(Instantiate(objPrefab, transform));
        }
    }

    public GameObject RequestObject()
    {
        foreach (GameObject obj in objPool)
        {
            if (!obj.activeSelf)
            {
                return obj;
            }
        }

        return objPool[0]; // Take the oldest one
    }
}

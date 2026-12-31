using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PoolManager : MonoBehaviour
{
    public GameObject spellPrefab;
    public List<GameObject> pooledSpells;
    public int amount = 20;
    private void Awake()
    {
        StartPool();
    }

    private void StartPool()
    {
        pooledSpells = new List<GameObject>();
        for (int i = 0; i < amount; i++)
        {
            var obj = Instantiate(spellPrefab, transform);
            obj.SetActive(false);
            pooledSpells.Add(obj);
        }
    }
    public GameObject GetPooledObject()
    {
        for (int i = 0; i < amount; i++)
        {
            if (!pooledSpells[i].activeInHierarchy)
            {
                return pooledSpells[i];
            }
        }
        return null;
    }
}

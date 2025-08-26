using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public List<GameObject> platform=new List<GameObject>();

    public GameObject topLine;
    public float spawnerTime;

    private float countTime;
    private Vector3 spawnPositon;

    public int spikeBallnum;

    // Update is called once per frame
    void Update()
    {
        countTime += Time.deltaTime;
        spawnPositon = transform.position;
        spawnPositon.x = Random.Range(-3.5f, 3.5f);

        if (countTime >= spawnerTime)
        {
            CreatePlatform();
            countTime = 0;
        }
    }

    void CreatePlatform()
    {
        int index=Random.Range(0, platform.Count);
        GameObject tPlatform = Instantiate(platform[index],spawnPositon,Quaternion.identity);
        tPlatform.gameObject.GetComponent<Platform>().topLine = topLine;
        tPlatform.transform.SetParent(this.gameObject.transform);
    }
}

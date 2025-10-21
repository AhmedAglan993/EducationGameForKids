using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class TileManager : MonoBehaviour
{
    public GameObject[] tilePrefab;
    public Transform playerTransform;
    private float spawnZ = 0.0f;
    private float tileLength = 100;
    private int ammOfTilesOnScreen = 7;
    private List<GameObject> activTiles;
    private float safeZon = 100.0f;
    private int lastPrefabeIndex = 0;
    // Use this for initialization
    void Start()
    {

        activTiles = new List<GameObject>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;

        for (int i = 0; i < ammOfTilesOnScreen; i++)
        {
            SpawnTiles();
        }
    }
    void Update()
    {
        if (playerTransform.transform.position.x - safeZon > (spawnZ - ammOfTilesOnScreen * tileLength))
        {
            for (int i = 0; i < ammOfTilesOnScreen; i++)
            {
                SpawnTiles();
            }
            DeleteTile();
        }
    }
    private void SpawnTiles(int prefabIndex = -1)
    {
        GameObject go;
        if (prefabIndex == -1)
        {
            go = Instantiate(tilePrefab[Random.Range(0, tilePrefab.Length)]) as GameObject;
        }
        else
        {
            go = Instantiate(tilePrefab[prefabIndex]) as GameObject;
        }
        go.transform.SetParent(transform);
        go.transform.position = Vector3.right * spawnZ;
        spawnZ += tileLength;
        activTiles.Add(go);
    }
    private void DeleteTile()
    {
        Destroy(activTiles[0]);
        activTiles.RemoveAt(0);
    }
    private int RandomPrefabeIndex()
    {
        if (tilePrefab.Length <= 1)
            return 0;
        int randomIndex = lastPrefabeIndex;
        while (randomIndex == lastPrefabeIndex)
        {
            randomIndex = Random.Range(0, tilePrefab.Length);
        }
        lastPrefabeIndex = randomIndex;
        return randomIndex;
    }
}
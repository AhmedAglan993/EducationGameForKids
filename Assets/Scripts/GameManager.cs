using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    public GameObject[] Obstacles;
    public List<GameObject> activeObstacles;
    private int ActiveObstaclesID = -1;
    private bool CoinAndObstacleCreated;
    private float FirstObstaclePosition;
    public GameObject MainCamera;
    void Start()
    {
        activeObstacles = new List<GameObject>();
        CreateNewObstacleStaff();
        ActiveObstaclesID = -1;
        CoinAndObstacleCreated = false;
    }
    void Update()
    {
        FirstObstaclePosition = CalculateObstaclesPositionToTheCamera();
        if (FirstObstaclePosition < MainCamera.transform.position.x - 50)
        {
            if (!CoinAndObstacleCreated)
            {
                Debug.Log("sssssssss");
                CreateNewObstacleStaff();
                DeleteObstacleStaff();
                CoinAndObstacleCreated = true;
            }
        }
    }
    private void CreateNewObstacleStaff()
    {
        activeObstacles.Add(Instantiate(Obstacles[Random.Range(0, Obstacles.Length)]) as GameObject);
        ActiveObstaclesID++;
        // StartCoroutine(WaitForRefalse());
    }
    private void DeleteObstacleStaff()
    {
        Destroy(activeObstacles[0]);
        activeObstacles.RemoveAt(0);
    }
    private float CalculateObstaclesPositionToTheCamera()
    {
        float firstObstacle = activeObstacles[0].transform.position.x;
        return firstObstacle;
    }
    IEnumerator WaitForRefalse()
    {
        yield return new WaitForSeconds(1.5f);
        CoinAndObstacleCreated = false;
    }
}
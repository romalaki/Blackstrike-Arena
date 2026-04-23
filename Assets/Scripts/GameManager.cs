using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;


public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private Records rec;

    [Header("UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI[] timeText;


    [NonSerialized] public int score = 0;
    [NonSerialized] public bool isGameOver = false;
    [NonSerialized] public float time = 0;


    private int round = 1;
    private int roundsToWin = 3;

    private List<GameObject> spawnedObjects;

    private float minDistance = 1.5f; // мінімальна відстань між об'єктами
    private int maxAttempts = 50;     // скільки разів пробувати знайти вільне місце

    private void Start()
    {
        spawnedObjects = new List<GameObject>();
        Time.timeScale = 1f;
        Spawn();
    }

    private void Update()
    {
        if (!isGameOver)
            time += Time.deltaTime;
        for (int i = 0; i < timeText.Length; i++)
        {
            timeText[i].text = $"{(int)(time / 60f):00}:{(int)(time % 60f):00}";
        }
    }

    private void Spawn()
    {
        float minX = Camera.main.ViewportToWorldPoint(new Vector3(0.1f, 0, 0)).x;
        float maxX = Camera.main.ViewportToWorldPoint(new Vector3(0.9f, 0, 0)).x;
        float minY = Camera.main.ViewportToWorldPoint(new Vector3(0, 0.1f, 0)).y;
        float maxY = Camera.main.ViewportToWorldPoint(new Vector3(0, 0.9f, 0)).y;

        maxY -= 2.5f;

        List<Vector3> usedPositions = new List<Vector3>();

        for (int i = 0; i < sprites.Length; i++)
        {
            Vector3 pos = GetFreePosition(minX, maxX, minY, maxY, usedPositions);
            usedPositions.Add(pos);

            spawnedObjects.Add(Instantiate(prefabToSpawn, pos, Quaternion.identity));
            spawnedObjects[i].GetComponent<SpriteRenderer>().sprite = sprites[i];
        }
    }

    private void Mix()
    {
        float minX = Camera.main.ViewportToWorldPoint(new Vector3(0.1f, 0, 0)).x;
        float maxX = Camera.main.ViewportToWorldPoint(new Vector3(0.9f, 0, 0)).x;
        float minY = Camera.main.ViewportToWorldPoint(new Vector3(0, 0.1f, 0)).y;
        float maxY = Camera.main.ViewportToWorldPoint(new Vector3(0, 0.9f, 0)).y;

        maxY -= 2.5f;

        List<Vector3> usedPositions = new List<Vector3>();

        for (int i = 0; i < spawnedObjects.Count; i++)
        {
            Vector3 pos = GetFreePosition(minX, maxX, minY, maxY, usedPositions);
            usedPositions.Add(pos);

            spawnedObjects[i].transform.position = pos;
            spawnedObjects[i].GetComponent<Clicked>().UnClick();
        }
    }


    private Vector3 GetFreePosition(float minX, float maxX, float minY, float maxY, List<Vector3> usedPositions)
    {
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector3 candidate = new Vector3(
                UnityEngine.Random.Range(minX, maxX),
                UnityEngine.Random.Range(minY, maxY),
                0);

            bool isFree = usedPositions.All(p => Vector3.Distance(p, candidate) >= minDistance);

            if (isFree) return candidate;
        }

        // Якщо за maxAttempts не знайшли — повертаємо останній варіант
        Debug.LogWarning("Не вдалося знайти вільну позицію!");
        return new Vector3(
            UnityEngine.Random.Range(minX, maxX),
            UnityEngine.Random.Range(minY, maxY),
            0);
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString()+"/"+sprites.Length;

        if (score >= sprites.Length)
        {
            if(round <  roundsToWin)
            {
                round++;
                score = 0;
                scoreText.text = score.ToString() + "/" + sprites.Length;
                Mix();
            }
            else
                GameOver();
        }
    }

    private void GameOver()
    {
        isGameOver = true;
        gameOverPanel.SetActive(true);
        rec.SaveScores();
    }
}

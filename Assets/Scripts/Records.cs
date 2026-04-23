using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Records : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    public void SaveScores()
    {
        float score = GetScore();

        if (score <= 0) return;

        CheckScore(score);
    }

    public void CheckScore(float score)
    {
        string savedScores = PlayerPrefs.GetString("TopScores", "");
        string currentDate = System.DateTime.Now.ToString("dd.MM");

        List<ScoreRecord> topScores = string.IsNullOrEmpty(savedScores)
            ? new List<ScoreRecord>()
            : savedScores.Split('!').Select(ScoreRecord.FromString).ToList();

        int insertIndex = topScores.FindIndex(r => score > r.score);
        bool isTopScore = insertIndex != -1 || topScores.Count < 3;

        if (insertIndex != -1)
            topScores.Insert(insertIndex, new ScoreRecord(score, currentDate));
        else if (topScores.Count < 3)
            topScores.Add(new ScoreRecord(score, currentDate));

        topScores = topScores.Take(3).ToList();
        PlayerPrefs.SetString("TopScores", string.Join("!", topScores.Select(r => r.ToString())));

        if (!isTopScore)
            LastScore(score);

        PlayerPrefs.Save();
    }

    private void LastScore(float score)
    {

        string savedScores = PlayerPrefs.GetString("LastScores", "");
        string currentDate = System.DateTime.Now.ToString("dd.MM");

        List<ScoreRecord> lastScores = string.IsNullOrEmpty(savedScores)
            ? new List<ScoreRecord>()
            : savedScores.Split('!').Select(ScoreRecord.FromString).ToList();

        lastScores.Insert(0, new ScoreRecord(score, currentDate));
        lastScores = lastScores.Take(3).ToList();

        PlayerPrefs.SetString("LastScores", string.Join("!", lastScores.Select(r => r.ToString())));
        PlayerPrefs.Save();
    }

    private float GetScore()
    {
        return gameManager.time;
    }
}

public struct ScoreRecord
{
    public float score;
    public string date;

    public ScoreRecord(float score, string date)
    {
        this.score = score;
        this.date = date;
    }

    public override string ToString()
    {
        return score + "|" + date;
    }

    public static ScoreRecord FromString(string s)
    {
        string[] parts = s.Split('|');
        float score = float.Parse(parts[0]);
        string date = parts[1];
        return new ScoreRecord(score, date);
    }
}
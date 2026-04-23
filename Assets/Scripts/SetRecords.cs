using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class SetRecords : MonoBehaviour
{
    [SerializeField] private GameObject[] best_logos;
    [SerializeField] private GameObject[] last_logos;
    [SerializeField] private TextMeshProUGUI[] best_texts_score;
    [SerializeField] private TextMeshProUGUI[] best_texts_date;

    [SerializeField] private TextMeshProUGUI[] last_texts_score;
    [SerializeField] private TextMeshProUGUI[] last_texts_date;

    [SerializeField] private TextMeshProUGUI ifNone;

    void Start()
    {
        //ifNone.gameObject.SetActive(false);
        DisplayTopScores();
        DisplayLastScores();
    }

    private void DisplayTopScores()
    {
        string savedScores = PlayerPrefs.GetString("TopScores");

        if (string.IsNullOrEmpty(savedScores)) { 
            ifNone.gameObject.SetActive(true);
            return;
        }

        ifNone.gameObject.SetActive(false);
        List<ScoreRecord> topScores = string.IsNullOrEmpty(savedScores)
           ? new List<ScoreRecord>()
           : savedScores.Split('!').Select(ScoreRecord.FromString).ToList();

        for (int i = 0; i < topScores.Count && i < best_texts_score.Length; i++)
        {
            best_logos[i].SetActive(true);
            Debug.Log($"Top Score {i}: {topScores[i].score} on {topScores[i].date}");
            best_texts_score[i].text = $"{(int)(topScores[i].score / 60f):00}:{(int)(topScores[i].score % 60f):00}";
            best_texts_date[i].text = topScores[i].date;
        }
    }

    private void DisplayLastScores()
    {
        string savedScores = PlayerPrefs.GetString("LastScores");

        if (string.IsNullOrEmpty(savedScores))
        {
            return;
        }
        List<ScoreRecord> topScores = string.IsNullOrEmpty(savedScores)
           ? new List<ScoreRecord>()
           : savedScores.Split('!').Select(ScoreRecord.FromString).ToList();

        for (int i = 0; i < topScores.Count && i < last_texts_score.Length; i++)
        {
            last_logos[i].SetActive(true);
            Debug.Log($"Last Score {i}: {topScores[i].score} on {topScores[i].date}");
            last_texts_score[i].text = $"{(int)(topScores[i].score / 60f):00}:{(int)(topScores[i].score % 60f):00}";
            last_texts_date[i].text = topScores[i].date;
        }
    }
}

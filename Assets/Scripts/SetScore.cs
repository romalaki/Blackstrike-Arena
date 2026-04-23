using TMPro;
using UnityEngine;

public class SetScore : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TextMeshProUGUI[] texts;


    void Update()
    {
        for(int i = 0; i < texts.Length; i++)
        {
            texts[i].text = gameManager.score.ToString();
        }
    }
}

using System;
using UnityEngine;

public class Clicked : MonoBehaviour
{
    [SerializeField] private GameObject _objectToActivate;
    private GameManager gameManager;
    private bool isClicked = false;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

    }

    public void OnMouseDown()
    {
        Click();
    }

    public void Click()
    {
        if (!isClicked)
        {
            isClicked = true;
            _objectToActivate.SetActive(true);
            gameManager.IncreaseScore();
        }
    }

    public void UnClick()
    {
        isClicked = false;
        _objectToActivate.SetActive(false);
    }
}

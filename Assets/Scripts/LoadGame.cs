using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadGame : MonoBehaviour
{
    [SerializeField] private GameObject load0;
    [SerializeField] private GameObject load100;
    [SerializeField] private float loadDuration = 2f;

    private RectTransform fillRect;
    private float fullWidth;

    void Start()
    {
        fillRect = load100.GetComponent<RectTransform>();
        fullWidth = fillRect.sizeDelta.x;

        fillRect.sizeDelta = new Vector2(0, fillRect.sizeDelta.y);

        fillRect.pivot = new Vector2(0f, 0.5f);

        StartCoroutine(LoadRoutine());
    }

    private IEnumerator LoadRoutine()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("MainMenu");
        asyncLoad.allowSceneActivation = false;

        float elapsed = 0f;

        while (elapsed < loadDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / loadDuration);

            fillRect.sizeDelta = new Vector2(fullWidth * progress, fillRect.sizeDelta.y);

            yield return null;
        }

        fillRect.sizeDelta = new Vector2(fullWidth, fillRect.sizeDelta.y);
        asyncLoad.allowSceneActivation = true;
    }
}
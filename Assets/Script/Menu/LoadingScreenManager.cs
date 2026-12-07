using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class LoadingScreenManager : MonoBehaviour
{
    [Header("Configuración de Carga")]
    [SerializeField] private string sceneToLoad = "Nivel2";
    [SerializeField] private Slider progressBar;
    [SerializeField] private TMP_Text progressText;

    [Header("Sistema de Frases Psicológicas")]
    [SerializeField] private GameObject textPrefab;
    [SerializeField] private RectTransform textContainer;

    [TextArea(2, 3)]
    [SerializeField]
    private List<string> unsettlingPhrases = new List<string>()
    {
        "No puedes huir",
        "Ríndete",
        "Jamás alcanzarás el final",
        "La muerte es la única opción",
        "Estás atrapado aquí",
        "Todo lo que haces es en vano",
        "Te están observando",
        "¿Por qué sigues intentándolo?",
        "El dolor no es real, pero el miedo sí",
        "La oscuridad sera tu unica salvacion"
    };

    [Header("Tiempos")]
    [SerializeField] private float phraseSpawnInterval = 0.8f;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.visible = false;

        StartCoroutine(LoadLevelAsyncRoutine());
        StartCoroutine(SpawnPhrasesRoutine());
    }

    IEnumerator LoadLevelAsyncRoutine()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneToLoad);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            if (progressBar != null) progressBar.value = progress;
            if (progressText != null) progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";

            if (operation.progress >= 0.9f)
            {
                yield return new WaitForSeconds(1.5f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    IEnumerator SpawnPhrasesRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(phraseSpawnInterval);

            if (textPrefab != null && textContainer != null && unsettlingPhrases.Count > 0)
            {
                CreateRandomPhrase();
            }
        }
    }

    void CreateRandomPhrase()
    {
        GameObject newTextObj = Instantiate(textPrefab, textContainer);
        TMP_Text tmpText = newTextObj.GetComponent<TMP_Text>();

        if (tmpText != null)
        {
            int randomIndex = Random.Range(0, unsettlingPhrases.Count);
            tmpText.text = unsettlingPhrases[randomIndex];

            RectTransform rectTransform = newTextObj.GetComponent<RectTransform>();
            float randomX = Random.Range(-Screen.width * 0.35f, Screen.width * 0.35f);
            float randomY = Random.Range(-Screen.height * 0.35f, Screen.height * 0.35f);
            rectTransform.anchoredPosition = new Vector2(randomX, randomY);

            rectTransform.localScale = Vector3.one * Random.Range(0.8f, 1.4f);
            rectTransform.localRotation = Quaternion.Euler(0, 0, Random.Range(-8f, 8f));

            Destroy(newTextObj, 3.5f);
        }
    }
}
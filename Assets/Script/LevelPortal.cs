using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour
{
    [Header("Configuración del Nivel")]
    public string loadingSceneName = "PantallaCarga";

    public float activationDistance = 2.0f;

    [Header("Efecto Visual (Opcional)")]
    public float rotationSpeed = 50f;
    public bool rotatePortal = true;

    private Transform playerTransform;
    private bool isLoading = false;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
        else
        {
            Debug.LogError("¡No se encontró ningún objeto con el Tag 'Player'!");
        }
    }

    void Update()
    {
        if (rotatePortal)
        {
            transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
        }

        if (playerTransform == null || isLoading) return;

        float distance = Vector3.Distance(transform.position, playerTransform.position);
        if (distance <= activationDistance)
        {
            LoadLoadingScreen();
        }
    }

    void LoadLoadingScreen()
    {
        isLoading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(loadingSceneName);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, activationDistance);
    }
}
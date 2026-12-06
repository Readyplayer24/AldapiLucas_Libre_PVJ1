using UnityEngine;

public class InteractPrompt : MonoBehaviour
{
    [Header("Configuración")]
    public float showDistance = 3.0f;
    private Transform playerCamera;
    private Transform playerTransform;
    private GameObject canvasObject;

    void Start()
    {
        if (Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }

        canvasObject = gameObject;

        if (canvasObject != null)
        {
            canvasObject.SetActive(false);
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance <= showDistance)
        {
            if (!canvasObject.activeSelf) canvasObject.SetActive(true);

            if (playerCamera != null)
            {
                transform.LookAt(transform.position + playerCamera.rotation * Vector3.forward,
                                 playerCamera.rotation * Vector3.up);
            }
        }
        else
        {
            if (canvasObject.activeSelf) canvasObject.SetActive(false);
        }
    }
}
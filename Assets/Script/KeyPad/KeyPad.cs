using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class KeyPad : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private TMP_Text Ans;
    [SerializeField] private GameObject keypadPanel;
    [SerializeField] private GameObject interactPrompt;

    [Header("Configuración")]
    private string Answer = "9480";
    public float interactionDistance = 4f;
    private bool playerNear = false;
    private bool isOpen = false;

    [Header("Puerta")]
    public Transform doorTransform;
    public float slideHeight = 3f;
    public float slideSpeed = 2f;
    private Vector3 closedPosition;
    private Vector3 targetPosition;

    private Transform playerTransform;

    void Start()
    {
        if (keypadPanel != null) keypadPanel.SetActive(false);
        if (interactPrompt != null) interactPrompt.SetActive(false);

        if (doorTransform != null)
        {
            closedPosition = doorTransform.position;
            targetPosition = closedPosition;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
        else
        {
            Debug.LogError("¡No se encontró ningún objeto con el Tag 'Player' en la escena!");
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        float distance = Vector3.Distance(transform.position, playerTransform.position);
        playerNear = distance <= interactionDistance;

        if (interactPrompt != null && !isOpen)
        {
            bool shouldShow = playerNear && (keypadPanel != null && !keypadPanel.activeSelf);
            if (interactPrompt.activeSelf != shouldShow)
            {
                interactPrompt.SetActive(shouldShow);
            }
        }

        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (playerNear && kb.eKey.wasPressedThisFrame && !isOpen)
        {
            ToggleKeypad();
        }

        if (!playerNear && keypadPanel != null && keypadPanel.activeSelf)
        {
            CloseKeypad();
        }

        if (doorTransform != null)
        {
            doorTransform.position = Vector3.MoveTowards(doorTransform.position, targetPosition, slideSpeed * Time.unscaledDeltaTime);
        }
    }

    void ToggleKeypad()
    {
        if (keypadPanel != null)
        {
            bool willBeActive = !keypadPanel.activeSelf;
            keypadPanel.SetActive(willBeActive);

            if (willBeActive)
            {
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                if (interactPrompt != null) interactPrompt.SetActive(false);
            }
            else
            {
                CloseKeypad();
            }
        }
    }

    public void CloseKeypad()
    {
        if (keypadPanel != null)
        {
            keypadPanel.SetActive(false);
        }
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (interactPrompt != null && playerNear && !isOpen)
        {
            interactPrompt.SetActive(true);
        }
    }

    public void Number(int number)
    {
        if (Ans != null)
        {
            Ans.text += number.ToString();
        }
    }

    public void CloseButton()
    {
        if (Ans != null) Ans.text = ""; 
        CloseKeypad();
    }

    public void Execute()
    {
        if (Ans != null)
        {
            if (Ans.text == Answer)
            {
                Debug.Log("Correct");
                UnlockDoor();
                CloseKeypad();
            }
            else
            {
                Debug.Log("Incorrect");
                Ans.text = "";
            }
        }
    }

    void UnlockDoor()
    {
        isOpen = true;
        if (interactPrompt != null) interactPrompt.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (doorTransform != null)
        {
            targetPosition = closedPosition + Vector3.up * slideHeight;
        }
    }
}
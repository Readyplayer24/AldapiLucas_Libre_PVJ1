using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class KeypadDoor : MonoBehaviour
{
    [Header("Configuración")]
    public string correctCode = "1950";
    public float interactionDistance = 3f;
    private string enteredCode = "";
    private bool isOpen = false;
    private bool playerNear = false;
    private bool uiActive = false;

    [Header("Referencias UI")]
    public GameObject interactPromptUI;
    public GameObject keypadCanvas;
    public TMP_Text codeDisplayText;

    [Header("Referencias Visuales")]
    public Renderer vSymbolRenderer;
    public Material redMaterial;
    public Material greenMaterial;

    [Header("Puerta")]
    public Transform doorTransform;
    public float slideHeight = 3f;
    public float slideSpeed = 2f;
    private Vector3 closedPosition;
    private Vector3 targetPosition;

    void Start()
    {
        if (doorTransform != null)
        {
            closedPosition = doorTransform.position;
            targetPosition = closedPosition;
        }

        if (interactPromptUI != null) interactPromptUI.SetActive(false);
        if (keypadCanvas != null) keypadCanvas.SetActive(false);

        if (vSymbolRenderer != null && redMaterial != null)
        {
            vSymbolRenderer.material = redMaterial;
        }
    }

    void Update()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.transform.position);
        playerNear = distance <= interactionDistance;

        if (interactPromptUI != null && !isOpen)
        {
            interactPromptUI.SetActive(playerNear && !uiActive);
        }

        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (playerNear && kb.eKey.wasPressedThisFrame && !isOpen)
        {
            uiActive = !uiActive;
            if (keypadCanvas != null) keypadCanvas.SetActive(uiActive);
            if (uiActive) enteredCode = "";
        }

        if (!playerNear && uiActive)
        {
            uiActive = false;
            if (keypadCanvas != null) keypadCanvas.SetActive(false);
        }

        if (uiActive && !isOpen)
        {
            HandleKeypadInput(kb);
        }

        if (doorTransform != null)
        {
            doorTransform.position = Vector3.MoveTowards(doorTransform.position, targetPosition, slideSpeed * Time.deltaTime);
        }
    }

    void HandleKeypadInput(Keyboard kb)
    {
        string pressedKey = "";

        if (kb.digit0Key.wasPressedThisFrame || kb.numpad0Key.wasPressedThisFrame) pressedKey = "0";
        if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) pressedKey = "1";
        if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) pressedKey = "2";
        if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame) pressedKey = "3";
        if (kb.digit4Key.wasPressedThisFrame || kb.numpad4Key.wasPressedThisFrame) pressedKey = "4";
        if (kb.digit5Key.wasPressedThisFrame || kb.numpad5Key.wasPressedThisFrame) pressedKey = "5";
        if (kb.digit6Key.wasPressedThisFrame || kb.numpad6Key.wasPressedThisFrame) pressedKey = "6";
        if (kb.digit7Key.wasPressedThisFrame || kb.numpad7Key.wasPressedThisFrame) pressedKey = "7";
        if (kb.digit8Key.wasPressedThisFrame || kb.numpad8Key.wasPressedThisFrame) pressedKey = "8";
        if (kb.digit9Key.wasPressedThisFrame || kb.numpad9Key.wasPressedThisFrame) pressedKey = "9";

        if (pressedKey != "" && enteredCode.Length < 4)
        {
            enteredCode += pressedKey;
        }

        if (kb.backspaceKey.wasPressedThisFrame && enteredCode.Length > 0)
        {
            enteredCode = enteredCode.Substring(0, enteredCode.Length - 1);
        }

        if (codeDisplayText != null)
        {
            codeDisplayText.text = enteredCode;
        }

        if (enteredCode.Length == 4)
        {
            if (enteredCode == correctCode)
            {
                UnlockDoor();
            }
            else
            {
                enteredCode = "";
            }
        }
    }

    void UnlockDoor()
    {
        isOpen = true;
        uiActive = false;
        if (keypadCanvas != null) keypadCanvas.SetActive(false);
        if (interactPromptUI != null) interactPromptUI.SetActive(false);

        if (vSymbolRenderer != null && greenMaterial != null)
        {
            vSymbolRenderer.material = greenMaterial;
        }

        if (doorTransform != null)
        {
            targetPosition = closedPosition + Vector3.up * slideHeight;
        }
    }
}
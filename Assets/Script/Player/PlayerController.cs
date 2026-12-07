using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private Animator animator;

    [Header("Salud")]
    public HealthData healthData;
    public Slider healthBarSlider;

    [Header("Movimiento")]
    public float walkSpeed = 4f;
    public float runSpeed = 8f;
    public float gravity = -9.81f;

    private Vector3 velocity;
    private bool isGrounded;

    [Header("Detección de Suelo")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        if (healthData != null)
        {
            if (healthData.currentHealth <= 0) healthData.ResetHealth();
            UpdateUI();
        }
    }

    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = 0f;
        float z = 0f;
        bool isRunning = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x = -1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x = 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) z = -1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) z = 1f;

            isRunning = Keyboard.current.leftShiftKey.isPressed && z > 0;
        }

        float currentSpeed = isRunning ? runSpeed : walkSpeed;
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * currentSpeed * Time.deltaTime);

        float inputMagnitude = new Vector2(x, z).magnitude;
        float animationSpeed = inputMagnitude * (isRunning ? 6f : 3f);

        if (animator != null)
        {
            animator.SetFloat("Speed", animationSpeed);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    public void Heal(float amount)
    {
        if (healthData == null) return;

        healthData.currentHealth += amount;

        if (healthData.currentHealth > healthData.maxHealth)
        {
            healthData.currentHealth = healthData.maxHealth;
        }

        UpdateUI();
        Debug.Log("¡Jugador curado! Vida actual: " + healthData.currentHealth);
    }

    public void TakeDamage(float amount)
    {
        if (healthData == null) return;

        healthData.currentHealth -= amount;
        UpdateUI();

        if (healthData.currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateUI()
    {
        if (healthBarSlider != null)
        {
            healthBarSlider.value = healthData.currentHealth / healthData.maxHealth;
        }
    }

    void Die()
    {
        Debug.Log("Jugador muerto - Cargando Game Over...");

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene("Game Over");
    }
}
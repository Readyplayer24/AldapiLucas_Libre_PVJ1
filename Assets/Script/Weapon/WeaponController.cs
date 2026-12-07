using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class WeaponController : MonoBehaviour
{
    [Header("Referencias")]
    public Camera fpsCamera;
    public Animator playerAnimator;
    public Transform muzzlePoint;
    [SerializeField] private TMP_Text ammoText;

    [Header("Parámetros del Arma")]
    public float range = 100f;
    public float damage = 25f;
    public float fireRate = 0.15f;
    private float nextTimeToFire = 0f;

    [Header("Sistema de Munición")]
    public int maxAmmoInMag = 10;
    private int currentAmmo;
    public int totalReserveAmmo = 30;

    [Header("VFX y Audio")]
    public ParticleSystem muzzleFlash;
    public GameObject impactEffectPrefab;
    public AudioSource weaponAudioSource;
    public AudioClip shootClip;
    public AudioClip reloadClip;

    void Start()
    {
        currentAmmo = maxAmmoInMag;
        UpdateAmmoUI();
    }

    void Update()
    {
        if (Mouse.current == null) return;

        if (Time.timeScale == 0f) return;

        bool isAiming = Mouse.current.rightButton.isPressed;
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("isAiming", isAiming);
        }

        bool isFiring = Mouse.current.leftButton.isPressed;
        if (isFiring && Time.time >= nextTimeToFire)
        {
            if (currentAmmo > 0)
            {
                nextTimeToFire = Time.time + fireRate;
                Shoot();
            }
            else
            {
                Debug.Log("¡Sin munición! Presiona R para recargar.");
            }
        }

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            if (currentAmmo < maxAmmoInMag && totalReserveAmmo > 0)
            {
                Reload();
            }
        }
    }

    void Shoot()
    {
        currentAmmo--;
        UpdateAmmoUI();

        Camera cam = fpsCamera != null ? fpsCamera : Camera.main;
        if (cam == null) return;

        if (muzzleFlash != null) muzzleFlash.Play();
        if (weaponAudioSource != null && shootClip != null)
        {
            weaponAudioSource.PlayOneShot(shootClip);
        }

        Vector3 originPoint = muzzlePoint != null ? muzzlePoint.position : cam.transform.position;

        Vector3 direction = muzzlePoint != null ? muzzlePoint.forward : cam.transform.forward;

        RaycastHit hit;
        Vector3 targetPoint;

        if (Physics.Raycast(originPoint, direction, out hit, range))
        {
            targetPoint = hit.point;

            Debug.DrawLine(originPoint, targetPoint, Color.red, 1.0f);

            if (impactEffectPrefab != null)
            {
                GameObject impact = Instantiate(impactEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impact, 1.5f);
            }

            EnemyAI enemy = hit.transform.GetComponentInParent<EnemyAI>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Debug.Log("¡IMPACTO! Le diste al enemigo. Daño: " + damage);
            }
        }
        else
        {
            targetPoint = originPoint + direction * range;

            Debug.DrawLine(originPoint, targetPoint, Color.yellow, 1.0f);
            Debug.Log("Disparo al aire.");
        }
    }

    void Reload()
    {
        int bulletsNeeded = maxAmmoInMag - currentAmmo;

        if (totalReserveAmmo >= bulletsNeeded)
        {
            currentAmmo = maxAmmoInMag;
            totalReserveAmmo -= bulletsNeeded;
        }
        else
        {
            currentAmmo += totalReserveAmmo;
            totalReserveAmmo = 0;
        }

        if (weaponAudioSource != null && reloadClip != null)
        {
            weaponAudioSource.PlayOneShot(reloadClip);
        }

        Debug.Log("Recargando arma...");
        UpdateAmmoUI();
    }

    void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = $"{currentAmmo} / {totalReserveAmmo}";
        }
    }

    public void AddAmmo(int amount)
    {
        totalReserveAmmo += amount;
        UpdateAmmoUI();
    }
}
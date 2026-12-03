using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    [Header("Referencias")]
    public Camera fpsCamera;
    public Animator playerAnimator;
    public Transform muzzlePoint;

    [Header("Parámetros del Arma")]
    public float range = 100f;
    public float damage = 25f;
    public float fireRate = 0.15f;
    private float nextTimeToFire = 0f;

    [Header("VFX y Audio")]
    public ParticleSystem muzzleFlash;
    public GameObject impactEffectPrefab;
    public TrailRenderer bulletTrailPrefab;
    public AudioSource weaponAudioSource;
    public AudioClip shootClip;

    void Update()
    {
        if (Mouse.current == null) return;

        bool isAiming = Mouse.current.rightButton.isPressed;
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("isAiming", isAiming);
        }

        bool isFiring = Mouse.current.leftButton.isPressed;
        if (isAiming && isFiring && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        Camera cam = fpsCamera != null ? fpsCamera : Camera.main;
        if (cam == null) return;

        if (muzzleFlash != null) muzzleFlash.Play();
        if (weaponAudioSource != null && shootClip != null)
        {
            weaponAudioSource.PlayOneShot(shootClip);
        }

        RaycastHit hit;
        Vector3 targetPoint;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, range))
        {
            targetPoint = hit.point;

            if (impactEffectPrefab != null)
            {
                GameObject impact = Instantiate(impactEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impact, 1.5f);
            }

            EnemyAI enemy = hit.transform.GetComponentInParent<EnemyAI>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
        else
        {
            targetPoint = cam.transform.position + cam.transform.forward * range;
        }

        if (bulletTrailPrefab != null && muzzlePoint != null)
        {
            TrailRenderer trail = Instantiate(bulletTrailPrefab, muzzlePoint.position, Quaternion.identity);
            StartCoroutine(SpawnTrail(trail, targetPoint));
        }
    }

    private IEnumerator SpawnTrail(TrailRenderer trail, Vector3 hitPoint)
    {
        float time = 0f;
        Vector3 startPosition = trail.transform.position;

        while (time < 1f)
        {
            trail.transform.position = Vector3.Lerp(startPosition, hitPoint, time);
            time += Time.deltaTime / trail.time;
            yield return null;
        }

        trail.transform.position = hitPoint;
        Destroy(trail.gameObject, trail.time);
    }
}
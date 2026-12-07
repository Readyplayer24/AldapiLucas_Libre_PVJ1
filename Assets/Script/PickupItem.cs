using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public enum ItemType { Ammo, Health }
    public ItemType type;

    public int ammoAmount = 10;
    public float healAmount = 25f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (type == ItemType.Ammo)
            {
                WeaponController weapon = other.GetComponentInChildren<WeaponController>();
                if (weapon != null)
                {
                    weapon.AddAmmo(ammoAmount);
                    Debug.Log("¡Munición recogida!");
                    Destroy(gameObject);
                }
            }
            else if (type == ItemType.Health)
            {
                PlayerController player = other.GetComponent<PlayerController>();
                if (player != null)
                {
                    player.Heal(healAmount);
                    Debug.Log("¡Vida recogida!");
                    Destroy(gameObject);
                }
            }
        }
    }
}
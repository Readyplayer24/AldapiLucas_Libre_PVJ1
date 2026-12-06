using UnityEngine;

[CreateAssetMenu(fileName = "HealthData", menuName = "ScriptableObjects/HealthData")]
public class HealthData : ScriptableObject
{
    public float maxHealth = 100f;
    public float currentHealth;

    public void ResetHealth()
    {
        currentHealth = maxHealth;
    }
}
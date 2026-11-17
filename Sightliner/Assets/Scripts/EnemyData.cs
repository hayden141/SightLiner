using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "GridSniper/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Enemy Stats")]
    public string enemyName = "Runner";
    public int health = 1;
    public float movementSpeed = 3f;
    public int scoreValue = 100;
    public Color enemyColor = Color.white;
}
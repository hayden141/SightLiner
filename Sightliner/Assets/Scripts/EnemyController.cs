using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Data Reference")]
    public EnemyData data;
    private int currentHealth;

    [Header("Precise Tower Pathing Settings (Stretched & Balanced)")]
    public int currentFloor = 1;
    public int maxFloors = 4;

    // Stretched out horizontal bounds (covers full screen width instead of middle third)
    private float leftX = -600f;
    private float rightX = 600f;
    private float startY = -600f;
    private float floorHeightStep = 200f;

    private Vector3 targetPosition;
    private int pathStep = 0;
    private TextMesh healthText;

    void Start()
    {
        if (data != null && currentHealth == 0)
        {
            InitializeEnemy();
        }
    }

    public void InitializeEnemy()
    {
        currentHealth = data.health;

        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.color = data.enemyColor;
        }

        GameObject textObj = new GameObject("HealthText");
        textObj.transform.SetParent(transform);
        textObj.transform.localPosition = new Vector3(0, 80f, 0);
        healthText = textObj.AddComponent<TextMesh>();
        healthText.characterSize = 10f;
        healthText.fontSize = 64;
        healthText.anchor = TextAnchor.MiddleCenter;
        healthText.alignment = TextAlignment.Center;
        healthText.color = Color.white;
        UpdateHealthUI();

        // Start at bottom-left corner
        transform.position = new Vector3(leftX, startY, 700f);
        SetNextTarget();
    }

    void Update()
    {
        if (data == null) return;

        // Determine speed: horizontal marches use enemy data speed, stairs use a clean consistent climb speed
        bool isClimbingStairs = (pathStep % 2 == 1);
        float currentSpeed = isClimbingStairs ? 150f : data.movementSpeed * 15f;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, currentSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 2f)
        {
            AdvancePath();
        }
    }

    void SetNextTarget()
    {
        float currentY = startY + ((currentFloor - 1) * floorHeightStep);

        switch (pathStep)
        {
            case 0: // Floor 1: Walk from Left to Right
                targetPosition = new Vector3(rightX, currentY, 700f);
                break;
            case 1: // Go straight Up 200 (Stairs on Right)
                targetPosition = new Vector3(rightX, currentY + floorHeightStep, 700f);
                break;
            case 2: // Floor 2: Walk from Right to Left
                targetPosition = new Vector3(leftX, currentY, 700f);
                break;
            case 3: // Go straight Up 200 (Stairs on Left)
                targetPosition = new Vector3(leftX, currentY + floorHeightStep, 700f);
                break;
            case 4: // Floor 3: Walk from Left to Right
                targetPosition = new Vector3(rightX, currentY, 700f);
                break;
            case 5: // Go straight Up 200 (Stairs on Right)
                targetPosition = new Vector3(rightX, currentY + floorHeightStep, 700f);
                break;
            case 6: // Floor 4: Walk from Right to Left
                targetPosition = new Vector3(leftX, currentY, 700f);
                break;
        }
    }

    void AdvancePath()
    {
        pathStep++;
        currentFloor = (pathStep / 2) + 1;

        if (pathStep > 6)
        {
            TriggerLossCondition();
            return;
        }

        SetNextTarget();
    }

    void TriggerLossCondition()
    {
        Debug.Log("GAME OVER: Enemy reached the top-left on Floor 4! Base breached.");

        GameObject[] allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in allEnemies)
        {
            Destroy(enemy);
        }

        UIManager ui = FindObjectOfType<UIManager>();
        if (ui != null) ui.ShowGameOverScreen();
    }

    public void TakeDamage(int damage)
    {
        if (data == null) return;

        currentHealth -= damage;
        UpdateHealthUI();
        Debug.Log($"{data.enemyName} took {damage} damage! Health: {currentHealth}/{data.health}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = $"HP: {currentHealth}";
        }
    }

    string GetEnemyName() => data != null ? data.enemyName : "Enemy";

    void Die()
    {
        Debug.Log($"{GetEnemyName()} destroyed!");

        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null)
        {
            gm.CheckRoundProgress();
        }

        Destroy(gameObject);
    }
}
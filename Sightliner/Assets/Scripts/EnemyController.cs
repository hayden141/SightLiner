using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Data Reference")]
    public EnemyData data;
    private int currentHealth;

    [Header("2D Sprite & Hitbox Setup")]
    [Tooltip("Fallback sprite if EnemyData has no sprite or walk frames assigned.")]
    public Sprite enemySprite;
    public float spriteScale = 1f;
    public bool invertFlipX = false;
    private SpriteRenderer spriteRenderer;
    private Vector3 lastPosition;

    [Header("Sprite Animation")]
    public float defaultWalkFps = 4f;
    private float frameTimer = 0f;
    private int currentFrameIndex = 0;

    [Header("Final Wave Sniper Glint Settings")]
    public float sniperStopDuration = 4f;
    public GameObject glintObject;
    public AudioClip sniperBangSound;

    private bool isSnipingPaused = false;
    private bool hasTriggeredMidHallGlintOnCurrentStep = false;
    private int lastCheckedPathStep = -1;
    private float glintTimer = 0f;

    [Header("Precise Tower Pathing Settings (Stretched & Balanced)")]
    public int currentFloor = 1;
    public int maxFloors = 4;
    public float topFloorClimbMultiplier = 1.25f;
    public float leftAscentShift = 35f;

    private float leftX = -600f;
    private float rightX = 600f;
    private float startY = -600f;
    private float floorHeightStep = 200f;
    private float finalFloorY;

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
        isSnipingPaused = false;
        glintTimer = 0f;
        frameTimer = 0f;
        currentFrameIndex = 0;
        pathStep = 0;
        currentFloor = 1;
        finalFloorY = startY + ((maxFloors - 1) * floorHeightStep);
        hasTriggeredMidHallGlintOnCurrentStep = false;
        lastCheckedPathStep = -1;

        MeshRenderer meshRend = GetComponent<MeshRenderer>();
        if (meshRend != null)
        {
            meshRend.enabled = false;
        }

        SetupSpriteVisual();
        SetupGlintVisual();
        SetupHealthText();

        transform.position = new Vector3(leftX, startY, 700f);
        lastPosition = transform.position;
        SetNextTarget();
        UpdateSpriteFacing();
    }

    void SetupSpriteVisual()
    {
        if (spriteRenderer == null)
        {
            Transform existingSprite = transform.Find("Enemy2DSprite");
            GameObject spriteObj = existingSprite != null ? existingSprite.gameObject : new GameObject("Enemy2DSprite");
            spriteObj.transform.SetParent(transform);
            spriteObj.transform.localPosition = Vector3.zero;

            spriteRenderer = spriteObj.GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = spriteObj.AddComponent<SpriteRenderer>();
            }
        }

        spriteRenderer.transform.localScale = new Vector3(spriteScale, spriteScale, 1f);

        if (data != null && data.walkSprites != null && data.walkSprites.Length > 0)
        {
            spriteRenderer.sprite = data.walkSprites[0];
        }
        else
        {
            Sprite chosenSprite = (data != null && data.enemySprite != null) ? data.enemySprite : enemySprite;
            if (chosenSprite != null)
            {
                spriteRenderer.sprite = chosenSprite;
            }
            else if (spriteRenderer.sprite == null)
            {
                Texture2D tex = Texture2D.whiteTexture;
                spriteRenderer.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            }
        }

        spriteRenderer.color = Color.white;
    }

    void UpdateSpriteAnimation()
    {
        if (spriteRenderer == null || data == null) return;

        if (isSnipingPaused)
        {
            if (data.sniperAimSprite != null)
            {
                spriteRenderer.sprite = data.sniperAimSprite;
            }
            return;
        }

        if (data.walkSprites == null || data.walkSprites.Length == 0)
        {
            Sprite fallback = data.enemySprite != null ? data.enemySprite : enemySprite;
            if (fallback != null)
            {
                spriteRenderer.sprite = fallback;
            }
            return;
        }

        float fps = data.walkFrameRate > 0f ? data.walkFrameRate : defaultWalkFps;
        float frameInterval = 1f / fps;

        frameTimer += Time.deltaTime;
        if (frameTimer >= frameInterval)
        {
            frameTimer -= frameInterval;
            currentFrameIndex = (currentFrameIndex + 1) % data.walkSprites.Length;
            if (data.walkSprites[currentFrameIndex] != null)
            {
                spriteRenderer.sprite = data.walkSprites[currentFrameIndex];
            }
        }
    }

    void SetupGlintVisual()
    {
        if (glintObject == null)
        {
            Transform existingGlint = transform.Find("SniperGlint");
            if (existingGlint != null)
            {
                glintObject = existingGlint.gameObject;
            }
            else
            {
                glintObject = new GameObject("SniperGlint");
                glintObject.transform.SetParent(transform);
                glintObject.transform.localPosition = new Vector3(0f, 0.75f * spriteScale, 0f);
                glintObject.transform.localScale = Vector3.one * (0.35f * spriteScale);

                SpriteRenderer glintSr = glintObject.AddComponent<SpriteRenderer>();
                Texture2D tex = Texture2D.whiteTexture;
                glintSr.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                glintSr.color = Color.yellow;
                glintSr.sortingOrder = 20;
            }
        }

        glintObject.SetActive(false);
    }

    void SetupHealthText()
    {
        if (healthText == null)
        {
            GameObject textObj = new GameObject("HealthText");
            textObj.transform.SetParent(transform);
            textObj.transform.localPosition = new Vector3(0f, 1.25f * spriteScale, 0f);
            healthText = textObj.AddComponent<TextMesh>();
            healthText.characterSize = 0.25f;
            healthText.fontSize = 64;
            healthText.anchor = TextAnchor.MiddleCenter;
            healthText.alignment = TextAlignment.Center;
            healthText.color = Color.white;
        }

        UpdateHealthUI();
    }

    void Update()
    {
        if (data == null) return;

        FaceCamera();

        if (isSnipingPaused)
        {
            UpdateSpriteAnimation();

            glintTimer += Time.deltaTime;
            if (glintObject != null)
            {
                float pulse = 0.7f + 0.3f * Mathf.Sin(Time.time * 18f);
                glintObject.transform.localScale = Vector3.one * (0.35f * spriteScale * pulse);
            }

            if (glintTimer >= sniperStopDuration)
            {
                if (sniperBangSound != null)
                {
                    AudioSource.PlayClipAtPoint(sniperBangSound, Camera.main != null ? Camera.main.transform.position : transform.position);
                }
                TriggerLossCondition();
            }
            lastPosition = transform.position;
            return;
        }

        if (pathStep != lastCheckedPathStep)
        {
            lastCheckedPathStep = pathStep;
            hasTriggeredMidHallGlintOnCurrentStep = false;
        }

        bool isHorizontalHall = (pathStep % 2 == 0);
        if (currentFloor >= 3 && isHorizontalHall && !hasTriggeredMidHallGlintOnCurrentStep && IsFinalWaveSniper())
        {
            if (Mathf.Abs(transform.position.x) <= 25f)
            {
                hasTriggeredMidHallGlintOnCurrentStep = true;
                EnterSniperGlintState();
                lastPosition = transform.position;
                return;
            }
        }

        bool isClimbingStairs = (pathStep % 2 == 1);
        float currentSpeed = isClimbingStairs ? 150f : data.movementSpeed * 15f;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, currentSpeed * Time.deltaTime);
        UpdateSpriteAnimation();
        UpdateSpriteFacing();
        lastPosition = transform.position;

        if (Vector3.Distance(transform.position, targetPosition) < 2f)
        {
            AdvancePath();
        }
    }

    void UpdateSpriteFacing()
    {
        if (spriteRenderer == null) return;

        float dx = transform.position.x - lastPosition.x;
        if (Mathf.Abs(dx) <= 0.001f)
        {
            dx = targetPosition.x - transform.position.x;
        }

        if (Mathf.Abs(dx) > 0.001f)
        {
            bool movingRight = dx > 0f;
            spriteRenderer.flipX = invertFlipX ? movingRight : !movingRight;
        }
    }

    bool IsFinalWaveSniper()
    {
        if (data == null || data.enemyName != "Sniper") return false;
        GameManager gm = FindObjectOfType<GameManager>();
        return gm != null && gm.currentRound >= gm.maxRounds;
    }

    void EnterSniperGlintState()
    {
        isSnipingPaused = true;
        glintTimer = 0f;
        if (data != null && data.sniperAimSprite != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = data.sniperAimSprite;
        }
        if (glintObject != null)
        {
            glintObject.SetActive(true);
        }
    }

    void FaceCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        if (spriteRenderer != null)
        {
            spriteRenderer.transform.forward = cam.transform.forward;
        }
        if (glintObject != null && glintObject.activeSelf)
        {
            glintObject.transform.forward = cam.transform.forward;
        }
        if (healthText != null)
        {
            healthText.transform.forward = cam.transform.forward;
        }
    }

    void SetNextTarget()
    {
        float currentY = startY + ((currentFloor - 1) * floorHeightStep);
        float adjustedLeftX = leftX - leftAscentShift;

        switch (pathStep)
        {
            case 0:
                targetPosition = new Vector3(rightX, currentY, 700f);
                break;
            case 1:
                targetPosition = new Vector3(rightX, currentY + floorHeightStep, 700f);
                break;
            case 2:
                targetPosition = new Vector3(adjustedLeftX, currentY, 700f);
                break;
            case 3:
                targetPosition = new Vector3(adjustedLeftX, currentY + floorHeightStep, 700f);
                break;
            case 4:
                targetPosition = new Vector3(rightX, currentY, 700f);
                break;
            case 5:
                finalFloorY = currentY + (floorHeightStep * topFloorClimbMultiplier);
                targetPosition = new Vector3(rightX, finalFloorY, 700f);
                break;
            case 6:
                targetPosition = new Vector3(adjustedLeftX, finalFloorY, 700f);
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
        Debug.Log("GAME OVER: Base breached or final-wave sniper shot went unanswered!");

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

    void Die()
    {
        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null)
        {
            gm.CheckRoundProgress();
        }

        Destroy(gameObject);
    }
}
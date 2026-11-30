using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class GridSniperShooting : MonoBehaviour
{
    [Header("References")]
    public WeaponManager weaponManager;

    [Header("Camera & Layers")]
    public Camera mainCamera;
    public LayerMask enemyLayer;

    [Header("Muzzle Flash")]
    public GameObject muzzleFlashPrefab;
    public Transform muzzleSpawnPoint;
    public float muzzleFlashLifetime = 0.08f;

    [Header("Hit VFX & HUD Hit Marker")]
    public GameObject hitEffectPrefab;
    public GameObject explosiveHitPrefab;
    public float hitEffectLifetime = 0.35f;
    public Image hitMarkerImage;
    public float hitMarkerDuration = 0.12f;
    public Color normalHitColor = Color.white;
    public Color explosiveHitColor = Color.red;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip standardShootSound;
    public AudioClip explosiveShootSound;
    public AudioClip emptyClickSound;

    private float hitMarkerTimer = 0f;

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (weaponManager == null) weaponManager = GetComponent<WeaponManager>();

        if (hitMarkerImage != null)
        {
            hitMarkerImage.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        UpdateHitMarker();

        if (Keyboard.current != null)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame && weaponManager != null)
            {
                weaponManager.StartReload();
            }

            if (Keyboard.current.eKey.wasPressedThisFrame && weaponManager != null)
            {
                weaponManager.ToggleAmmoType(!weaponManager.usingExplosiveAmmo);
            }
        }

        if (TryGetShotInput(out Vector2 screenPosition))
        {
            ProcessShot(screenPosition);
        }
    }

    void UpdateHitMarker()
    {
        if (hitMarkerImage == null || !hitMarkerImage.gameObject.activeSelf) return;

        hitMarkerTimer -= Time.deltaTime;
        if (hitMarkerTimer <= 0f)
        {
            hitMarkerImage.gameObject.SetActive(false);
        }
    }

    void TriggerHitMarker(bool wasExplosive)
    {
        if (hitMarkerImage == null) return;

        hitMarkerImage.color = wasExplosive ? explosiveHitColor : normalHitColor;
        hitMarkerImage.gameObject.SetActive(true);
        hitMarkerTimer = hitMarkerDuration;
    }

    bool TryGetShotInput(out Vector2 screenPosition)
    {
        screenPosition = Vector2.zero;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            screenPosition = Mouse.current.position.ReadValue();
            return true;
        }

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            screenPosition = Touchscreen.current.primaryTouch.position.ReadValue();
            return true;
        }

        return false;
    }

    void ProcessShot(Vector2 screenPosition)
    {
        if (weaponManager != null && !weaponManager.TryFire())
        {
            if (audioSource != null && emptyClickSound != null)
                audioSource.PlayOneShot(emptyClickSound);
            return;
        }

        bool wasExplosive = weaponManager != null && weaponManager.usingExplosiveAmmo;
        TriggerFiringFX(wasExplosive, screenPosition);

        Ray ray = mainCamera.ScreenPointToRay(screenPosition);
        RaycastHit[] hits = Physics.RaycastAll(ray, Mathf.Infinity, enemyLayer);

        if (hits.Length > 0)
        {
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            int maxTargets = 3;
            int targetsHitCount = 0;
            HashSet<EnemyController> damagedEnemies = new HashSet<EnemyController>();

            for (int i = 0; i < hits.Length; i++)
            {
                if (targetsHitCount >= maxTargets) break;

                EnemyController enemy = hits[i].collider.GetComponent<EnemyController>();

                if (enemy != null && !damagedEnemies.Contains(enemy))
                {
                    bool isHeavy = enemy.data != null && enemy.data.enemyName == "Heavy";
                    bool isPrimaryTarget = (i == 0);

                    if (isHeavy && !isPrimaryTarget)
                    {
                        continue;
                    }

                    damagedEnemies.Add(enemy);
                    targetsHitCount++;

                    int damage = wasExplosive ? 3 : 1;
                    enemy.TakeDamage(damage);

                    GameObject effectToSpawn = wasExplosive && explosiveHitPrefab != null ? explosiveHitPrefab : hitEffectPrefab;
                    if (effectToSpawn != null)
                    {
                        GameObject vfx = Instantiate(effectToSpawn, hits[i].point, Quaternion.LookRotation(hits[i].normal));
                        Destroy(vfx, hitEffectLifetime);
                    }
                }
            }

            if (damagedEnemies.Count > 0)
            {
                TriggerHitMarker(wasExplosive);
            }

            GameManager gm = GetComponent<GameManager>();
            if (gm != null)
            {
                gm.Invoke("CheckRoundProgress", 0.1f);
            }
        }
    }

    void TriggerFiringFX(bool isExplosive, Vector2 screenPosition)
    {
        AudioClip clipToPlay = isExplosive && explosiveShootSound != null ? explosiveShootSound : standardShootSound;
        if (audioSource != null && clipToPlay != null)
        {
            audioSource.PlayOneShot(clipToPlay);
        }

        if (muzzleFlashPrefab != null)
        {
            Vector3 spawnPos;
            Quaternion spawnRot;

            if (muzzleSpawnPoint != null)
            {
                spawnPos = muzzleSpawnPoint.position;
                spawnRot = muzzleSpawnPoint.rotation;
            }
            else
            {
                Ray flashRay = mainCamera.ScreenPointToRay(screenPosition);
                spawnPos = flashRay.GetPoint(1.5f);
                spawnRot = Quaternion.LookRotation(flashRay.direction);
            }

            GameObject flash = Instantiate(muzzleFlashPrefab, spawnPos, spawnRot);
            Destroy(flash, muzzleFlashLifetime);
        }
    }
}
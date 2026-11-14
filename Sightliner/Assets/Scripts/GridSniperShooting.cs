using UnityEngine;
using UnityEngine.InputSystem;

public class GridSniperShooting : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag your WeaponManager component here (or keep on the same GameObject).")]
    public WeaponManager weaponManager;

    [Header("Camera & Layers")]
    [Tooltip("Assign your main isometric camera here.")]
    public Camera mainCamera;
    [Tooltip("Layer mask used to identify your 4 enemy types.")]
    public LayerMask enemyLayer;

    [Header("Asset Placeholders (Audio & VFX)")]
    [Tooltip("Slot for your muzzle flash particle effect prefab.")]
    public GameObject muzzleFlashPrefab;
    [Tooltip("Slot for your bullet impact / hit particle effect prefab.")]
    public GameObject hitEffectPrefab;
    [Tooltip("Slot for your explosive bullet impact effect.")]
    public GameObject explosiveHitPrefab;
    [Tooltip("Audio source component for weapon sounds.")]
    public AudioSource audioSource;
    [Tooltip("Audio clip for standard weapon fire.")]
    public AudioClip standardShootSound;
    [Tooltip("Audio clip for explosive weapon fire.")]
    public AudioClip explosiveShootSound;
    [Tooltip("Audio clip when clicking with an empty clip.")]
    public AudioClip emptyClickSound;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (weaponManager == null)
            weaponManager = GetComponent<WeaponManager>();
    }

    void Update()
    {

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
            {
                audioSource.PlayOneShot(emptyClickSound);
            }
            Debug.Log("Cannot fire: Reloading or out of ammo!");
            return;
        }

        bool wasExplosive = weaponManager != null && weaponManager.usingExplosiveAmmo;

        TriggerFiringFX(wasExplosive);

        Ray ray = mainCamera.ScreenPointToRay(screenPosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, enemyLayer))
        {
            Debug.Log($"Hit Enemy Target: {hit.collider.gameObject.name} | Explosive Mode: {wasExplosive}");

       
            GameObject effectToSpawn = wasExplosive && explosiveHitPrefab != null ? explosiveHitPrefab : hitEffectPrefab;
            if (effectToSpawn != null)
            {
                Instantiate(effectToSpawn, hit.point, Quaternion.LookRotation(hit.normal));
            }
        }
        else
        {
            Debug.Log($"Shot missed / Hit background. | Explosive Mode: {wasExplosive}");
        }
    }

    void TriggerFiringFX(bool isExplosive)
    {
        AudioClip clipToPlay = isExplosive && explosiveShootSound != null ? explosiveShootSound : standardShootSound;

        if (audioSource != null && clipToPlay != null)
        {
            audioSource.PlayOneShot(clipToPlay);
        }

        if (muzzleFlashPrefab != null)
        {

        }
    }
}
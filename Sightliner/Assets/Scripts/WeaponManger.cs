using UnityEngine;
using System;

public class WeaponManager : MonoBehaviour
{
    [Header("Ammo Settings")]
    public int maxClipSize = 30;
    public int currentClipAmmo;

    [Header("Special Ammo (Explosive Constraint)")]
    public int maxExplosivePerRound = 3;
    public int currentExplosiveAmmo;

    [Header("Weapon States")]
    public bool isReloading = false;
    public bool usingExplosiveAmmo = false;

    public event Action<int, int> OnAmmoChanged;
    public event Action<int> OnExplosiveAmmoChanged;

    void Start()
    {
        ResetRoundAmmo();
    }

    public void ResetRoundAmmo()
    {
        currentClipAmmo = maxClipSize;
        currentExplosiveAmmo = maxExplosivePerRound;
        isReloading = false;

        NotifyUI();
        Debug.Log("Round Ammo Initialized: Clip full, 3 Explosive rounds loaded.");
    }

    public bool TryFire()
    {
        if (isReloading) return false;

        if (usingExplosiveAmmo)
        {
            if (currentExplosiveAmmo > 0)
            {
                currentExplosiveAmmo--;
                NotifyUI();
                Debug.Log($"Fired EXPLOSIVE round! Remaining: {currentExplosiveAmmo}/3");
                return true;
            }
            else
            {
                Debug.LogWarning("Out of explosive ammo for this round! Switching to standard.");
                usingExplosiveAmmo = false;
            }
        }

        if (currentClipAmmo > 0)
        {
            currentClipAmmo--;
            NotifyUI();
            Debug.Log($"Fired standard round. Clip: {currentClipAmmo}/{maxClipSize}");

            if (currentClipAmmo <= 0)
            {
                StartReload();
            }
            return true;
        }
        else
        {
            Debug.Log("Clip empty! Press reload.");
            return false;
        }
    }

    public void StartReload()
    {
        if (isReloading || currentClipAmmo == maxClipSize) return;

        isReloading = true;
        Debug.Log("Reloading magazine... (Infinite reserves)");
        Invoke("CompleteReload", 1.5f);
    }

    void CompleteReload()
    {
        currentClipAmmo = maxClipSize;
        isReloading = false;
        NotifyUI();
        Debug.Log("Reload complete. Clip refilled from infinite reserves.");
    }

    public void ToggleAmmoType(bool explosive)
    {
        usingExplosiveAmmo = explosive;
        Debug.Log($"Ammo type switched. Explosive Mode: {usingExplosiveAmmo}");
    }

    void NotifyUI()
    {
        OnAmmoChanged?.Invoke(currentClipAmmo, maxClipSize);
        OnExplosiveAmmoChanged?.Invoke(currentExplosiveAmmo);
    }
}
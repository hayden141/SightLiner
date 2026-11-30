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

    [Header("Reload Settings")]
    public float reloadDuration = 1.5f;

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
        CancelInvoke(nameof(CompleteReload));
        currentClipAmmo = maxClipSize;
        currentExplosiveAmmo = maxExplosivePerRound;
        isReloading = false;

        NotifyUI();
    }

    public bool TryFire()
    {
        if (isReloading)
        {
            return false;
        }

        if (usingExplosiveAmmo && currentExplosiveAmmo > 0)
        {
            currentExplosiveAmmo--;
            NotifyUI();
            return true;
        }

        if (currentClipAmmo <= 0)
        {
            StartReload();
            return false;
        }

        currentClipAmmo--;
        NotifyUI();

        if (currentClipAmmo <= 0)
        {
            StartReload();
        }

        return true;
    }

    public void StartReload()
    {
        if (isReloading || currentClipAmmo >= maxClipSize)
        {
            return;
        }

        CancelInvoke(nameof(CompleteReload));
        isReloading = true;
        Invoke(nameof(CompleteReload), reloadDuration);
    }

    void CompleteReload()
    {
        currentClipAmmo = maxClipSize;
        isReloading = false;
        NotifyUI();
    }

    public void ToggleAmmoType(bool explosive)
    {
        usingExplosiveAmmo = explosive;
    }

    void NotifyUI()
    {
        OnAmmoChanged?.Invoke(currentClipAmmo, maxClipSize);
        OnExplosiveAmmoChanged?.Invoke(currentExplosiveAmmo);
    }
}
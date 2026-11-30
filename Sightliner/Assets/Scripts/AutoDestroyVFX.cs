using UnityEngine;

public class AutoDestroyVFX : MonoBehaviour
{
    public float lifetime = 0.25f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
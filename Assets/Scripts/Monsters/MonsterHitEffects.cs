using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(HealthManager))]
public class MonsterHitEffects : MonoBehaviour
{
    [Header("Particles")]
    [SerializeField] private ParticleSystem hitParticles;
    [SerializeField] private int particleCount = 15;

    [Header("Hit Flash")]
    [SerializeField] private Renderer[] monsterRenderers;
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float flashDuration = 0.15f;

    private HealthManager healthManager;

    private Material[] materials;
    private Color[] originalColors;

    private Coroutine flashCoroutine;

    private void Awake()
    {
        healthManager = GetComponent<HealthManager>();

        List<Material> materialList = new();

        foreach (Renderer rend in monsterRenderers)
        {
            materialList.AddRange(rend.materials);
        }

        materials = materialList.ToArray();
        originalColors = new Color[materials.Length];

        for (int i = 0; i < materials.Length; i++)
        {
            originalColors[i] = materials[i].color;
        }
    }

    private void OnEnable()
    {
        healthManager.OnDamaged += HealthManager_OnDamaged;
    }

    private void OnDisable()
    {
        healthManager.OnDamaged -= HealthManager_OnDamaged;

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        ResetColors();
    }

    private void HealthManager_OnDamaged(float health, float damage)
    {
        PlayHitEffects();
    }

    public void PlayHitEffects()
    {
        if (hitParticles != null)
            hitParticles.Emit(particleCount);

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(HitFlash());
    }

    private IEnumerator HitFlash()
    {
        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            float t = elapsed / flashDuration;

            for (int i = 0; i < materials.Length; i++)
            {
                materials[i].color = Color.Lerp(
                    hitColor,
                    originalColors[i],
                    t
                );
            }

            elapsed += Time.deltaTime;

            yield return null;
        }

        ResetColors();

        flashCoroutine = null;
    }

    private void ResetColors()
    {
        if (materials == null)
            return;

        for (int i = 0; i < materials.Length; i++)
        {
            materials[i].color = originalColors[i];
        }
    }

    private void OnDestroy()
    {
        if (materials == null)
            return;

        foreach (Material material in materials)
        {
            Destroy(material);
        }
    }
}
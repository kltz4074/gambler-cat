using UnityEngine;
using System.Collections;

public class InspectingGunCode : InspectingGunBase
{
    private Coroutine colorChanging;

    [SerializeField] private CrankLever crankLever = null;
    [SerializeField] private PlayerController player = null;
    [SerializeField] private Material barMaterial;

    [Header("Charge Colors")]
    [SerializeField] private Color lowChargeColor = Color.white;
    [SerializeField] private Color mediumChargeColor = Color.yellow;
    [SerializeField] private Color highChargeColor = new Color(0.6f, 0f, 1f);

    [Header("Color Settings")]
    [SerializeField] private float colorChangeDuration = 0.3f;
    [SerializeField] private float emissionIntensity = 2f;

    private Color targetColor;
    private bool colorInitialized;

    protected override void StartInspecting()
    {
        base.StartInspecting();

        crankLever.enabled = true;
        crankLever.OnNewAngleAdded += CrankLever_OnOnNewAngleAdded;

        player.canWalk = false;
        player.canSprint = false;
        player.canJump = false;
        player.canLook = false;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        player.StopMovement();

        barMaterial.EnableKeyword("_EMISSION");

        UpdateChargeColor();
    }

    public override void EndInspecting()
    {
        base.EndInspecting();

        crankLever.OnNewAngleAdded -= CrankLever_OnOnNewAngleAdded;
        crankLever.enabled = false;

        player.canWalk = true;
        player.canSprint = true;
        player.canJump = true;
        player.canLook = true;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        if (colorChanging != null)
        {
            StopCoroutine(colorChanging);
            colorChanging = null;
        }

        colorInitialized = false;
    }

    private void CrankLever_OnOnNewAngleAdded(float angle)
    {
        gunData.AddCharge(
            (Mathf.Abs(angle) / 360f) * gunData.chargeRate
        );

        UpdateChargeColor();
    }

    private void UpdateChargeColor()
    {
        int currentCharge = gunData.CurrentCharge;

        Color newColor = currentCharge switch
        {
            >= 6 => highChargeColor,
            >= 3 => mediumChargeColor,
            _ => lowChargeColor
        };

        if (colorInitialized && targetColor == newColor)
            return;

        targetColor = newColor;
        colorInitialized = true;

        if (colorChanging != null)
            StopCoroutine(colorChanging);

        colorChanging = StartCoroutine(ChangeColor(newColor));
    }

    private IEnumerator ChangeColor(Color newColor)
    {
        Color startColor = barMaterial.color;

        Color startEmission = barMaterial.GetColor("_EmissionColor");
        Color targetEmission = newColor * emissionIntensity;

        float elapsed = 0f;

        while (elapsed < colorChangeDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / colorChangeDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            barMaterial.color = Color.Lerp(
                startColor,
                newColor,
                t
            );

            barMaterial.SetColor(
                "_EmissionColor",
                Color.Lerp(startEmission, targetEmission, t)
            );

            yield return null;
        }

        barMaterial.color = newColor;
        barMaterial.SetColor("_EmissionColor", targetEmission);

        colorChanging = null;
    }
}
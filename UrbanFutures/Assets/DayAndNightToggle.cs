using UnityEngine;

public class DayAndNightToggle : MonoBehaviour
{
    [Header("Lighting Settings")]
    public Light directionalLight;
    public float dayIntensity = 1.2f;
    public float nightIntensity = 0.2f;
    public Color dayLightColor = new Color(1f, 0.95f, 0.85f);
    public Color nightLightColor = new Color(0.2f, 0.3f, 0.6f);

    [Header("Sun Angles")]
    public Vector3 dayRotation = new Vector3(50f, -30f, 0f);
    public Vector3 nightRotation = new Vector3(-20f, -30f, 0f);

    [Header("Optional Skyboxes")]
    public Material daySkybox;
    public Material nightSkybox;

    private bool isDay = true;

    // Call this function from a UI Button's OnClick() event
    public void ToggleTimeOfDay()
    {
        isDay = !isDay;

        if (isDay)
        {
            directionalLight.transform.eulerAngles = dayRotation;
            directionalLight.intensity = dayIntensity;
            directionalLight.color = dayLightColor;
            if (daySkybox != null) RenderSettings.skybox = daySkybox;
        }
        else
        {
            directionalLight.transform.eulerAngles = nightRotation;
            directionalLight.intensity = nightIntensity;
            directionalLight.color = nightLightColor;
            if (nightSkybox != null) RenderSettings.skybox = nightSkybox;
        }

        // Updates global illumination to match the new skybox/lighting
        DynamicGI.UpdateEnvironment();
    }
    void Update()
    {
        // Works with Unity's default Input Manager (0 = Left Mouse Click)
        if (Input.GetKeyDown(KeyCode.N))
        {
            ToggleTimeOfDay();
        }
    }
}

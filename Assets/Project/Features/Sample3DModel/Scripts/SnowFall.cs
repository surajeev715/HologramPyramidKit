using UnityEngine;

public class SnowFall : MonoBehaviour
{
    [Tooltip("Material of the flakes, uses the Hologram/Snowflake shader.")]
    public Material flakeMaterial;

    [Tooltip("Height above the shape's center where the flakes appear. The hologram shows the shapes from about -0.5 to 0.5.")]
    public float topHeight = 0.8f;

    [Tooltip("Height above the shape's center where the slowest flakes have faded out.")]
    public float bottomHeight = -0.55f;

    [Tooltip("Half the width of the square area the flakes fall in.")]
    public float areaHalfWidth = 0.6f;

    [Tooltip("How many flakes appear per second.")]
    public float flakesPerSecond = 50f;

    [Tooltip("Slowest falling speed in units per second.")]
    public float minFallSpeed = 0.2f;

    [Tooltip("Fastest falling speed in units per second.")]
    public float maxFallSpeed = 0.3f;

    [Tooltip("Smallest flake diameter in units.")]
    public float minFlakeSize = 0.02f;

    [Tooltip("Largest flake diameter in units.")]
    public float maxFlakeSize = 0.04f;

    [Tooltip("How much the flakes drift sideways while they fall.")]
    public float drift = 0.08f;

    [Tooltip("How fast the sideways drift changes.")]
    public float driftFrequency = 0.5f;

    private const float SHOWN_UP = -1f;

    private const int MAX_FLAKES = 1000;

    private const float MIN_FLAKE_ALPHA = 0.6f;

    private const float FADE_IN_SHARE = 0.1f;
    private const float FADE_OUT_SHARE = 0.15f;

    private ParticleSystem _snow;
    private bool _isSnowing;

    void Awake()
    {
        _snow = CreateSnow();
    }

    void OnDisable()
    {
        _isSnowing = false;
        if (_snow != null)
        {
            _snow.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    public void SetSnowing(bool isSnowing)
    {
        if (isSnowing == _isSnowing || _snow == null)
        {
            return;
        }
        _isSnowing = isSnowing;

        if (isSnowing)
        {
            _snow.Play();
        }
        else
        {
            _snow.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    private ParticleSystem CreateSnow()
    {
        GameObject snowObject = new GameObject("Snow");
        snowObject.SetActive(false);
        snowObject.transform.SetParent(transform, false);
        snowObject.transform.localPosition = new Vector3(0f, SHOWN_UP * topHeight, 0f);

        ParticleSystem snow = snowObject.AddComponent<ParticleSystem>();

        float lifetime = (topHeight - bottomHeight) / minFallSpeed;

        ParticleSystem.MainModule main = snow.main;
        main.playOnAwake = false;
        main.loop = true;
        main.startLifetime = lifetime;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(minFlakeSize, maxFlakeSize);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, MIN_FLAKE_ALPHA), Color.white);
        main.maxParticles = MAX_FLAKES;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        ParticleSystem.EmissionModule emission = snow.emission;
        emission.rateOverTime = flakesPerSecond;

        ParticleSystem.ShapeModule shape = snow.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(2f * areaHalfWidth, 0f, 2f * areaHalfWidth);

        ParticleSystem.VelocityOverLifetimeModule velocity = snow.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = new ParticleSystem.MinMaxCurve(0f, 0f);
        velocity.y = new ParticleSystem.MinMaxCurve(-SHOWN_UP * minFallSpeed, -SHOWN_UP * maxFallSpeed);
        velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        ParticleSystem.NoiseModule noise = snow.noise;
        noise.enabled = true;
        noise.strength = drift;
        noise.frequency = driftFrequency;
        noise.quality = ParticleSystemNoiseQuality.Low;

        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, FADE_IN_SHARE),
                new GradientAlphaKey(1f, 1f - FADE_OUT_SHARE),
                new GradientAlphaKey(0f, 1f)
            });
        ParticleSystem.ColorOverLifetimeModule color = snow.colorOverLifetime;
        color.enabled = true;
        color.color = new ParticleSystem.MinMaxGradient(fade);

        ParticleSystemRenderer flakes = snowObject.GetComponent<ParticleSystemRenderer>();
        flakes.renderMode = ParticleSystemRenderMode.Billboard;
        flakes.sharedMaterial = flakeMaterial;
        flakes.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        flakes.receiveShadows = false;

        if (flakeMaterial == null)
        {
            Debug.LogWarning("[SnowFall] No flake material set, the snow is drawn with the error material.");
        }

        snowObject.SetActive(true);
        return snow;
    }
}

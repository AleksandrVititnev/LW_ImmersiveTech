using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MetalContactAudio : MonoBehaviour
{
    [Header("Audio Clips")]
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip scrapeClip;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource hitSource;
    [SerializeField] private AudioSource scrapeSource;

    [Header("Impact")]
    [SerializeField] private float minImpactSpeed = 0.35f;
    [SerializeField] private float fullImpactSpeed = 3f;
    [SerializeField] private float hitCooldown = 0.15f;

    [Header("Scraping")]
    [SerializeField] private float minScrapeSpeed = 0.12f;
    [SerializeField] private float fullScrapeSpeed = 1.5f;
    [SerializeField] private float maxScrapeVolume = 0.65f;
    [SerializeField] private float volumeSmooth = 10f;

    private float nextHitTime;
    private float lastContactTime = -10f;
    private float targetScrapeVolume;

    private void Awake()
    {
        if (hitSource != null)
        {
            hitSource.playOnAwake = false;
            hitSource.spatialBlend = 1f;
        }

        if (scrapeSource != null)
        {
            scrapeSource.playOnAwake = false;
            scrapeSource.loop = true;
            scrapeSource.spatialBlend = 1f;
            scrapeSource.clip = scrapeClip;
            scrapeSource.volume = 0f;
        }
    }

    private bool IsPumpSurface(Collision collision)
    {
        return collision.collider
            .GetComponentInParent<PumpMetalSurface>() != null;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!IsPumpSurface(collision))
            return;

        if (hitSource == null || hitClip == null)
            return;

        float speed = collision.relativeVelocity.magnitude;

        if (speed < minImpactSpeed || Time.time < nextHitTime)
            return;

        float volume = Mathf.InverseLerp(
            minImpactSpeed, fullImpactSpeed, speed);

        hitSource.PlayOneShot(hitClip, Mathf.Clamp01(volume));

        nextHitTime = Time.time + hitCooldown;
    }

    private void OnCollisionStay(Collision collision)
    {
        if (!IsPumpSurface(collision))
            return;

        if (scrapeSource == null || scrapeClip == null)
            return;

        lastContactTime = Time.time;

        // Приблизительная скорость касательного движения.
        Vector3 normal = collision.GetContact(0).normal;

        Vector3 tangentVelocity = Vector3.ProjectOnPlane(
            collision.relativeVelocity, normal);

        float scrapeSpeed = tangentVelocity.magnitude;

        float intensity = Mathf.InverseLerp(
            minScrapeSpeed, fullScrapeSpeed, scrapeSpeed);

        targetScrapeVolume = Mathf.Max(
            targetScrapeVolume,
            intensity * maxScrapeVolume);
    }

    private void Update()
    {
        if (scrapeSource == null || scrapeClip == null)
            return;

        if (Time.time - lastContactTime > 0.1f)
            targetScrapeVolume = 0f;

        scrapeSource.volume = Mathf.MoveTowards(
            scrapeSource.volume,
            targetScrapeVolume,
            volumeSmooth * Time.deltaTime);

        if (scrapeSource.volume > 0.01f)
        {
            if (!scrapeSource.isPlaying)
                scrapeSource.Play();
        }
        else if (scrapeSource.isPlaying)
        {
            scrapeSource.Stop();
        }

        targetScrapeVolume = 0f;
    }

    private void OnDisable()
    {
        if (scrapeSource != null)
            scrapeSource.Stop();
    }
}

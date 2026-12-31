using Unity.Cinemachine;
using UnityEngine;

public class BigRock : MonoBehaviour
{
    [SerializeField] AudioSource boulderSmashAudioSource;
    [SerializeField] ParticleSystem collisionParticleSystem;
    [SerializeField] float shakeModifier;
    [SerializeField] float rockCollisionCooldown = 1f;
    float rockCoolDownTimer = 0f;

    CinemachineImpulseSource cinemachineImpulseSource;

    void Awake()
    {
        cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
    }

    void Update()
    {
        rockCoolDownTimer += Time.deltaTime;
    }

    void OnCollisionEnter(Collision other)
    {
        if (rockCollisionCooldown > rockCoolDownTimer) return;
        FireImpulse();
        CollisionFx(other);
        rockCoolDownTimer = 0f;
    }

    private void FireImpulse()
    {
        float distance = Vector3.Distance(transform.position, Camera.main.transform.position);
        float shakeIntensity = 1f / distance * shakeModifier;
        shakeIntensity = Mathf.Min(shakeIntensity, 1);
        cinemachineImpulseSource.GenerateImpulse(shakeIntensity);
    }

    void CollisionFx(Collision other)
    {
        
        ContactPoint contactPoint = other.contacts[0];
        collisionParticleSystem.transform.position = contactPoint.point;
        collisionParticleSystem.Play();
        boulderSmashAudioSource.Play();
    }





}

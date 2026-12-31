using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float collisionCooldown = 1f;
    [SerializeField] float adjustChangeMoveSpeedAmount = -5f;
    LevelGenerator levelGenerator;
    void Start()
    {
        levelGenerator = FindFirstObjectByType<LevelGenerator>();
    }
    void Update() 
    {
        cooldownTimer += Time.deltaTime;
    }
    const string hitstring = "Hit";
    float cooldownTimer = 0f;
    void OnCollisionEnter(Collision collision)
    {
        if (cooldownTimer < collisionCooldown) return;
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            levelGenerator.ChangeChunkMoveSpeed(adjustChangeMoveSpeedAmount);
            animator.SetTrigger(hitstring);
            cooldownTimer = 0f;
        }
    }
}

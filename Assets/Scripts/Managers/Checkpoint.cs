using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] float checkpointExtensionTime = 5f;

    const string playerString = "Player";

    GameManager gameManager;

    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerString))
        {
            gameManager.IncreaseTime(checkpointExtensionTime);
        }
        
    }




}

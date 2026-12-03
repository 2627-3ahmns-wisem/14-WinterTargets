using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public GameManager gameManager;
    public float duration = 8f;
    public float lifeTime = 4f;
    public AudioClip powerUpSound;
    public bool isScoreToTimeBoost = false;
    public bool isBlizzardBoost = false;
    public bool isGoodTargetBoost = false;



    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        Destroy(gameObject, lifeTime);
    }

    private void OnMouseDown()
    {

        
        AudioSource.PlayClipAtPoint(powerUpSound, transform.position);
        
        if (isScoreToTimeBoost)
        {
            gameManager.ActivateScoreToTimeBoost(duration);
        }
        
        if (isBlizzardBoost)
        {
            gameManager.ActivateBlizzardBoost(duration);
        }

        if (isGoodTargetBoost)
        {
            gameManager.ActivateGoodTargetBoost(duration);
        }
        Destroy(gameObject);
    }
}
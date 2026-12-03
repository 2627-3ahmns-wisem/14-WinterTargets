using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public GameManager gameManager;
    public float duration = 8f;
    public float lifeTime = 4f;
    public AudioClip powerUpSound;
    public bool isScoreToTimeBoost = false;
    public bool isBlizzardBoost = false;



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
        else if (isBlizzardBoost)
        {
            gameManager.ActivateBlizzardBoost(duration);
        }
        else
        {
            gameManager.ActivateGoodTargetBoost(duration);
        }
        Destroy(gameObject);
    }
}
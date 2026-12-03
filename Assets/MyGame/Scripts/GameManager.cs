using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject[] targets;
    public GameObject parentOfTargets;
    public GameObject winSprite;
    public Text scoreText;
    private int score = 0;
    private bool win = false;
    public Text timeText;
    private float timeleft = 60f;

    public TMP_Text endScoreText;
    public TMP_Text highScoreText;
    private int highScore = 0;

    public GameObject Background;
    public GameObject powerUpPrefab;
    public GameObject timePowerUpPrefab;
    public GameObject BlizzardBoostPrefab;
    public GameObject superTargetPrefab;
    public float powerUpSpawnChance = 20f;
    public float boostTimer = 0f;
    public GameObject boostIndicator;
    public GameObject timeGainIndicator;
    public float timePowerupSpawnChance = 50f;
    public float timeGainTimer = 0f;
    public GameObject blizzardIndicator;
    public float blizzardTimer = 0f;
    public float blizzardChance = 10f;
    public float powerUpSuperSpawnChance = 5f;
    public float normalSpawnRate = 1f;
    public float blizzardSpawnRate = 0.5f;
    public float goodTargetBoostDuration = 8f;
    public float scoreToTimeBoostDuration = 8f;
    public float blizzardBoostDuration = 8f;
    


    // die Start Methode wird einmalig vor dem ersten Frame aufgerufen, in dem das Skript aktiv ist
    private void Start( )
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);

        boostTimer = 0f;
        timeGainTimer = 0f;
        blizzardTimer = 0f;
        
        SetSpawnRate(normalSpawnRate);

        Vector3 pos = Background.transform.localPosition;
        pos.x = Random.Range(-272f, 270f);
        Background.transform.localPosition = pos;

    }

    // die Update Methode wird einmal pro Frame aufgerufen, solange das Skript aktiv ist
    private void Update()
    {

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
        endScoreText.text = "Dein Score: " + score;
        highScoreText.text = "Highscore: " + highScore;
        
        //if the player hits 10 times, the player has won and the Spawn method will not called further. 
        if(win)
        {
            // CancelInvoke ist eine Methode, die das wiederholte Aufrufen einer Methode (hier "Spawn") wieder stoppt
            CancelInvoke("Spawn");
        }

        //every shoot (clicking left mouse button) produce a shooting sound.
        if (Input.GetMouseButtonDown(0))
        {
            gameObject.GetComponent<AudioSource>().Play();
        }

        if (!win)
        {
            timeleft -= Time.deltaTime;
            timeText.text = Mathf.CeilToInt(timeleft).ToString();

            if (timeleft <= 0)
            {
                win = true;
                winSprite.SetActive(true);
            }
        }

        if (win && Input.GetKeyDown(KeyCode.R))
        {
            NextRound();
        }

        if (boostTimer > 0f)
        {
            boostTimer -= Time.deltaTime;

            if (boostTimer <= 0f)
            {
                boostTimer = 0f;
                boostIndicator.SetActive(false);
            }
        }
        if (timeGainTimer > 0f)
        {
            timeGainTimer -= Time.deltaTime;

            if (timeGainTimer <= 0f)
            {
                timeGainTimer = 0f;

                if (timeGainIndicator != null)
                {
                    timeGainIndicator.SetActive(false);
                }
            }
        }
        if (blizzardTimer > 0f)
        {
            blizzardTimer -= Time.deltaTime;

            if (blizzardTimer <= 0f)
            {
                blizzardTimer = 0f;
                blizzardIndicator.SetActive(false);
                SetSpawnRate(normalSpawnRate);
            }

        }
    }

    //Spawn a target at a random position within a specified x and y range.
    //Instantiate (make a concrete GameObject, i.e., a clone from the given prefeb target) the target as a child
    //of the GameObject ParentTargets. In this case transform.localPosition instead of transform.position is important!!

    // Spawn ist eine Methode, die ein Zielobjekt (target) an einer zufälligen Position innerhalb eines bestimmten Bereichs erzeugt
        private void Spawn()
    {
        float randomX = Random.Range(-365f, 365f);
        float randomY = Random.Range(-202f, 202f);
        Vector2 random2DPosition = new Vector2(randomX, randomY);

        float zufall = Random.Range(0f, 100f);
        int index;

            if (boostTimer > 0f)
            {
                if (zufall < 70f)
                {
                    index = 0;
                }
                else
                {
                    index = 2;
                }
            }
            else if (blizzardTimer > 0f)
            {
                if (zufall < 65f)
                {
                    index = 0;
                }
                else if (zufall < 85f)
                {
                    index = 1;
                }
                else
                {
                    index = 2;
                }
            }
            else
            {
                if (zufall < 60f)
                {
                    index = 0;
                }
                else if (zufall < 90f)
                {
                    index = 1;
                }
                else
                {
                    index = 2;
                }
            }

        GameObject newTarget = Instantiate(targets[index], parentOfTargets.transform);
        newTarget.transform.localPosition = random2DPosition;

        if (Random.Range(0f, 100f) < powerUpSpawnChance)
        {
            GameObject newPowerUp = Instantiate(powerUpPrefab, parentOfTargets.transform);
            newPowerUp.transform.localPosition = random2DPosition;
        }

        if (Random.Range(0f, 100f) < timePowerupSpawnChance)
        {
            GameObject newTimePowerUp = Instantiate(timePowerUpPrefab, parentOfTargets.transform);
            newTimePowerUp.transform.localPosition = random2DPosition;
        }
        if (Random.Range(0f, 100f) < blizzardChance)
        {
            GameObject newBlizzardBoost = Instantiate(BlizzardBoostPrefab, parentOfTargets.transform);
            newBlizzardBoost.transform.localPosition = random2DPosition;
        }
        if (Random.Range(0f, 100f) < powerUpSuperSpawnChance)
        {
            GameObject newSuperBoost = Instantiate(superTargetPrefab, parentOfTargets.transform);
            newSuperBoost.transform.localPosition = random2DPosition;
        }
    }

    //is called in the class Target
        public void IncrementScore(int points)
    {
        if (win) return;

        score += points;
        print(score);

        if (timeGainTimer > 0f)
        {
            timeleft += points * 0.1f;
        }

        scoreText.text = score.ToString();

    }

    public void ActivateGoodTargetBoost(float duration)
    {
        boostTimer = duration;
        boostIndicator.SetActive(true);
    }

    public void ActivateGoodTargetBoostFromButton()
    {
        ActivateGoodTargetBoost(goodTargetBoostDuration);
    }

    public void ActivateBlizzardBoost(float duration)
    {
        blizzardTimer = duration;
        blizzardIndicator.SetActive(true);
        SetSpawnRate(blizzardSpawnRate);
    }

    public void ActivateBlizzardBoostFromButton()
    {
        ActivateBlizzardBoost(blizzardBoostDuration);
    }

    public void NextRound()
    {
        score = 0;
        scoreText.text = "0";
        win = false;
        timeleft = 60f;
        winSprite.SetActive(false);
        CancelInvoke("Spawn");
        InvokeRepeating("Spawn", 1f, 1f);
    }

    public void ActivateScoreToTimeBoost(float duration)
    {
        timeGainTimer = duration;
        
        if (timeGainIndicator != null)
        {
            timeGainIndicator.SetActive(true);
        }
    }

    public void ActivateScoreToTimeBoostFromButton()
    {
        ActivateScoreToTimeBoost(scoreToTimeBoostDuration);
    }

    private void SetSpawnRate(float repeatRate)
    {
    CancelInvoke("Spawn");
    InvokeRepeating("Spawn", repeatRate, repeatRate);
    }

    
}

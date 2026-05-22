using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : SingletonBehaviour<GameManager>
{
    [Header("Fruit")]
    [SerializeField] private GameObject[] fruits;
    [SerializeField] private Transform[] shotPositions;
    private bool[] isShotPositionTaken;

    [Header("GameStatus")]
    [SerializeField] private float gameTime = 60f;
    [SerializeField] private int startCountDown = 3;
    [SerializeField] private float minShotOffset = 0.1f;
    [SerializeField] private float maxShotOffset = 0.5f;
    [field: SerializeField] public float ShotForce { get; set; }

    [SerializeField] private int score = 0;

    public UnityEvent OnGameEnd = new UnityEvent();

    [Header("Game")]
    [SerializeField] private GameObject titleObj;
    [SerializeField] private GameObject gameEndObj;

    [Header("UI")]
    [SerializeField] private GameObject gameCanvas;
    [SerializeField] private TextMeshProUGUI startTimeText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private GameObject timeTextObj;
    [SerializeField] private GameObject scoreTextObj;
    [SerializeField] private GameObject finalScoreObj;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip gameReady;
    [SerializeField] private AudioClip gameEnd;
    [SerializeField] private AudioClip shotFruit;
    [SerializeField] private AudioClip boxSliced;

    private void Start()
    {
        isShotPositionTaken = new bool[shotPositions.Length];

        ReturnToTitle();
    }

    public void GameStart()
    {
        titleObj.SetActive(false);
        gameEndObj.SetActive(false);
        gameCanvas.SetActive(true);

        score = 0;
        AddScore(0);

        audioSource.PlayOneShot(gameReady);
        StartCoroutine(CoCountDown());
    }

    private IEnumerator CoCountDown()
    {
        timeTextObj.SetActive(false);
        scoreTextObj.SetActive(false);
        finalScoreObj.SetActive(false);
        startTimeText.gameObject.SetActive(true);

        int remainTime = startCountDown;
        do
        {
            startTimeText.text = remainTime.ToString();
            --remainTime;

            yield return new WaitForSeconds(1f);

        } while (remainTime > 0);

        startTimeText.text = "GameStart!";

        yield return new WaitForSeconds(1f);

        timeTextObj.SetActive(true);
        scoreTextObj.SetActive(true);
        finalScoreObj.SetActive(false);
        startTimeText.gameObject.SetActive(false);
        StartCoroutine(CoGameTime());
    }

    private IEnumerator CoGameTime()
    {
        int second = 0;
        float elapsedTime = 0f;

        float shotElapsedTime = 0f;
        float nextShotTime = 0f;

        timeText.text = second.ToString();
        nextShotTime = Random.Range(minShotOffset, maxShotOffset);

        while (true)
        {
            int newSecond = (int)(gameTime - elapsedTime);
            if(newSecond != second)
            {
                second = newSecond;
                timeText.text = second.ToString();
            }

            if (elapsedTime >= gameTime)
                break;

            if(shotElapsedTime >= nextShotTime)
            {
                shotElapsedTime -= nextShotTime;
                nextShotTime = Random.Range(minShotOffset, maxShotOffset);
                ShotFruit();
            }

            shotElapsedTime += Time.deltaTime;
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        GameOver();
    }

    private void ShotFruit()
    {
        for (int i = 0; i < isShotPositionTaken.Length; i++)
        {
            isShotPositionTaken[i] = false;
        }

        int fruitCount = Random.Range(0, 3);
        for (int i = 0; i < fruitCount; i++)
        {
            int fruitIndex = Random.Range(0, fruits.Length);
            GameObject f = Instantiate(fruits[fruitIndex]);
            SliceableFruit script = f.GetComponent<SliceableFruit>();
            script.OnFruitSliced.AddListener(AddScore);

            int positionIndex = 0;
            do {
                positionIndex = Random.Range(0, isShotPositionTaken.Length);
            } while (isShotPositionTaken[positionIndex] == true);

            isShotPositionTaken[positionIndex] = true;
            Transform shotPos = shotPositions[positionIndex];
            f.transform.position = shotPos.position;
            script.Shot();
            Destroy(f, 3f);
        }

        audioSource.PlayOneShot(shotFruit);
    }

    public void AddScore(int _score)
    {
        score += _score;
        scoreText.text = score.ToString();
    }

    public void GameOver()
    {
        StopAllCoroutines();
        OnGameEnd?.Invoke();

        audioSource.PlayOneShot(gameEnd);
        finalScoreText.text = score.ToString();

        ShowScore();
    }

    private void ShowScore()
    {
        timeTextObj.SetActive(false);
        scoreTextObj.SetActive(false);
        finalScoreObj.SetActive(true);
        startTimeText.gameObject.SetActive(false);

        titleObj.SetActive(false);
        gameEndObj.SetActive(true);
        gameCanvas.SetActive(true);
    }

    public void ReturnToTitle()
    {
        titleObj.SetActive(true);
        gameEndObj.SetActive(false);
        gameCanvas.SetActive(false);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        // 플레이 모드를 끄기
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void BoxCrated()
    {
        audioSource.PlayOneShot(boxSliced);
    }
}

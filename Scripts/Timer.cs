using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Timer : MonoBehaviour
{
    [SerializeField] private float timeForLevel = 60f;
    [SerializeField] private TextMeshProUGUI timerText;
    private float timeInBetween;

    public static Timer Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        timeInBetween = timeForLevel;
    }

    // Update is called once per frame
    void Update()
    {
        if(timeInBetween <= 0)
        {
            timeInBetween = timeForLevel;
            RestartGame();
        }
        else
        {
            timeInBetween -= Time.deltaTime;
            timerText.text = Mathf.Floor(timeInBetween) + "s";

        }
    }

    public void RestartGame()
    {
        Player.Instance.Die();
    }

    public void AddToTimeInBetween(float timeInBetween)
    {
        this.timeInBetween += timeInBetween;
    }
}

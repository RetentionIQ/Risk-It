using UnityEngine;
using UnityEngine.SceneManagement;

public class BiscuitManager : MonoBehaviour
{
    public static BiscuitManager Instance { get; private set; }

    private const string TOTAL_BISCUITS = "TOTALBISCUITS";

    private int totalBiscuits;

    public bool biscuitIsCollected;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        totalBiscuits = PlayerPrefs.GetInt(TOTAL_BISCUITS, 0);
    }

    public void BiscuitIsCollected()
    {
        biscuitIsCollected = true;
    }
    public void AddBiscuit()
    {
        if (biscuitIsCollected && PlayerPrefs.GetInt("LEVEL_" + SceneManager.GetActiveScene().buildIndex, 0) == 0)
        {
            totalBiscuits++;
            PlayerPrefs.SetInt(TOTAL_BISCUITS, totalBiscuits);
            PlayerPrefs.SetInt("LEVEL_" + SceneManager.GetActiveScene().buildIndex, 1);
        }
            
    }

    public int GetTotalBiscuits()
    {
        return totalBiscuits;
    }
}

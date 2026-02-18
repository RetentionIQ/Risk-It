using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class UpgradeManager : MonoBehaviour
{

    private int speedCost = 2;
    private int timeCost = 3;

    [SerializeField] private GameObject upgradePage;
    [SerializeField] private GameObject totalBiscuitsPage;



    [SerializeField] private TextMeshProUGUI description;
    [SerializeField] private TextMeshProUGUI totalBiscuits;

    private const string ACCEPTED_TEXT = "you upgraded!";
    private const string DECLINED_TEXT = "you don't have enough biscuits!";



     void Update()
    {
        if (Input.GetKeyDown(KeyCode.U))
        {
            upgradePage.SetActive(!upgradePage.activeSelf);
            totalBiscuitsPage.SetActive(upgradePage.activeSelf);
            totalBiscuits.text = BiscuitManager.Instance.GetTotalBiscuits().ToString();
        }
    }

   

    public IEnumerator<object> HideTheDescription()
    {
        yield return new WaitForSeconds(2f);
        description.gameObject.SetActive(false);
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class AbilityButton : MonoBehaviour
{

    private Ability currentAbility;

    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI nameText;
    private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI priceText;

    private const string ACCEPTED_TEXT = "you upgraded!";
    private const string DECLINED_TEXT = "you don't have enough biscuits!";

    private void Start()
    {
        descriptionText = AbilityManager.Instance.GetDescText();
        button.onClick.AddListener(TryToSelect);
    }

    public void TryToSelect()
    {
        if (BiscuitManager.Instance.GetTotalBiscuits() >= currentAbility.GetAbilityPrice())
        {
            currentAbility.Activate();
            button.interactable = false;
            descriptionText.gameObject.SetActive(true);
            descriptionText.text = ACCEPTED_TEXT;
            StartCoroutine(HideTheDescription());
        }
        else
        {
            descriptionText.gameObject.SetActive(true);
            descriptionText.text = DECLINED_TEXT;
        }
    }

    public void SetAbility(Ability ability)
    {
        currentAbility = ability;
        nameText.text = ability.GetAbilityName();
        priceText.text = ability.GetAbilityPrice().ToString();
    }

    public IEnumerator<object> HideTheDescription()
    {
        yield return new WaitForSeconds(2f);
        descriptionText.gameObject.SetActive(false);
    }
}

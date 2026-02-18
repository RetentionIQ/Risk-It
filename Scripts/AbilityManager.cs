using UnityEngine;
using TMPro;

public class AbilityManager : MonoBehaviour
{
    [SerializeField] private Transform abilityButton;

    public TextMeshProUGUI textDes;

    public static AbilityManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;

        foreach (Ability ability in gameObject.GetComponents<Ability>())
        {
            Transform spawnedButton = Instantiate(abilityButton, transform);
            spawnedButton.GetComponent<AbilityButton>().SetAbility(ability);
        }
    }

    public TextMeshProUGUI GetDescText()
    {
        return textDes;
    }
}

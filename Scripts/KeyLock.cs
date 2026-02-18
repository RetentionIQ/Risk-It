using UnityEngine;
using System;
using TMPro;

public class KeyLock : MonoBehaviour
{
    [SerializeField] private float distance = 4f;
    [SerializeField] private GameObject selected;
    [SerializeField] private TextMeshProUGUI lockText;


    public event EventHandler OnKeyUnlocked;
    private Player player;




    private void Start()
    {
        player = Player.Instance;
    }

    void Update()
    {
        if (player == null) return;

        if(Vector2.Distance(player.transform.position , transform.position) < distance)
        {

            selected.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
            {
                if (player.GetPlayerInventory().hasKey)
                {

                    OnKeyUnlocked?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        else
        {
            selected.SetActive(false);
        }
    }
}

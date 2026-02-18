using UnityEngine;

public class Door : MonoBehaviour
{
    public bool canEnter = false;
    private KeyLock keyLock;
    [SerializeField] private Color openColor;

    [SerializeField] private GameObject glowGameobject;
    [SerializeField] private SpriteRenderer[] spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        keyLock = GameObject.FindGameObjectWithTag("LOCK").GetComponent<KeyLock>();
    }

    void Start()
    {
        keyLock.OnKeyUnlocked += KeyLock_OnKeyUnlocked;
    }

    private void KeyLock_OnKeyUnlocked(object sender, System.EventArgs e)
    {
        for (int i = 0; i < spriteRenderer.Length; i++)
        {
            spriteRenderer[i].color = openColor; 
        }
        canEnter = true;
    }
}

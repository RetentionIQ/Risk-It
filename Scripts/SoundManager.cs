using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip jumpAudio;
    [SerializeField] private AudioClip damagedAudio;
    [SerializeField] private AudioClip clickAudio;
    [SerializeField] private AudioClip collectAudio;



    private void Start()
    {
        if(Player.Instance == null)
        {
            return;
        }
        Player.Instance.OnDead += Instance_OnDead;
        Player.Instance.GetPlayerMovements().OnJump += SoundManager_OnJump;
        Player.Instance.GetPlayerCollision().OnCollected += SoundManager_OnCollected;

    }

    private void SoundManager_OnCollected(object sender, System.EventArgs e)
    {
        AudioSource.PlayClipAtPoint(collectAudio, Vector2.zero);
    }

    private void SoundManager_OnJump(object sender, System.EventArgs e)
    {
        AudioSource.PlayClipAtPoint(jumpAudio, Vector2.zero);
    }

    private void Instance_OnDead(object sender, System.EventArgs e)
    {
        AudioSource.PlayClipAtPoint(damagedAudio, Vector2.zero);
        Invoke("ChangeScene", 1);

    }

    private void ChangeScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PlayClickSound()
    {
        AudioSource.PlayClipAtPoint(clickAudio, Vector2.zero);
    }

}

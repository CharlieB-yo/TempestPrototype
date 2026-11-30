using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSounds : MonoBehaviour
{
    public AudioClip[] moveSounds;
    private AudioSource audioSource;
    private int moveIndex = -1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = false;
        audioSource.playOnAwake = false;
        audioSource.pitch = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.aKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame)
        {
            PlayNext(moveSounds, ref moveIndex);
        }
    }

    void PlayNext(AudioClip[] clips, ref int index)
    {
        if (clips == null || clips.Length == 0) return;

        index = (index + 1) % clips.Length;
        audioSource.PlayOneShot(clips[index]);
    }
}

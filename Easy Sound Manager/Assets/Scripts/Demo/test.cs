using System.Collections;
using EasySoundManager;
using UnityEngine;
using UnityEngine.InputSystem;

public class test : MonoBehaviour
{
    [SerializeField] private AudioClip[] _audioClip;
    [SerializeField] private float _volume = 0.7f;
    [SerializeField] private float _pitch = 1f;

    [SerializeField] private float _playRate = 0.3f;
    private float nextPlayTime = 0;

    void Update()
    {
        if (Keyboard.current.spaceKey.isPressed)
        {
            if (nextPlayTime < Time.time)
            {
                PlaySound();
            }
        }
    }

    private void PlaySound()
    {
        EZSoundManager.instance.PlayRandomSound(_audioClip, transform.position, _volume, _pitch);
        nextPlayTime = Time.time + _playRate;
    }
}

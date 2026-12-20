using UnityEngine;
using EasySoundManager;

namespace EasySoundManager
{
    public class EasySoundPlayer : MonoBehaviour
    {
        [SerializeField] private AudioClip _AudioToPlay;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;
        [SerializeField, Range(-3, 3)] private float _pitch = 1f;

        public void Play()
        {
            EZSoundManager.instance.PlaySound(_AudioToPlay, transform.position, _volume, _pitch);
        }
    }
}

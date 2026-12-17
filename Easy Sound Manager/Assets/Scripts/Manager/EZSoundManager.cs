using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace EasySoundManager
{
    public class EZSoundManager : MonoBehaviour
    {
        public static EZSoundManager instance { get; private set; }

        [SerializeField] private AudioSource _AudioSourceReference;
        [SerializeField, Range(3, 20)] private int _minPoolSize = 5;
        [SerializeField, Range(20, 80)] private int _maxPoolSize = 50;
        [SerializeField] private bool _collectionCheck = true;
        private IObjectPool<AudioSource> _PoolAudioSource;

        private void Awake()
        {
            if (instance != null)
            {
                Debug.LogWarning($"There are Multiple Sound Manager instance: {this.name}\nPlease Remove one of them from the scene");
                Destroy(gameObject);
                return;
            }

            instance = this;
            _PoolAudioSource = new ObjectPool<AudioSource>(PoolCreateAudioSource, PoolGetAudioSource, PoolReleaseAudioSource, PoolDestroyAudioSource, _collectionCheck, _minPoolSize, _maxPoolSize);
        }

        #region Pool
        private AudioSource PoolCreateAudioSource()
        {
            AudioSource source = Instantiate(_AudioSourceReference, this.transform.position, Quaternion.identity, this.transform);
            source.gameObject.SetActive(false);
            source.playOnAwake = false;
            source.loop = false;
            source.volume = default;
            source.pitch = default;
            source.mute = true;

            return source;
        }

        private void PoolGetAudioSource(AudioSource source)
        {
            source.mute = false;
        }

        private void PoolReleaseAudioSource(AudioSource source)
        {
            source.mute = true;
            source.gameObject.SetActive(false);
        }

        private void PoolDestroyAudioSource(AudioSource audioSource)
        {
            if (audioSource != null)
            {
                Destroy(audioSource.gameObject);
            }
        }
        #endregion


        #region Helper Functions
        private void PlaySoundHelper(AudioClip clip, Vector3 position, float volume = 1, float pitch = 1)
        {
            if (clip == null)
            {
                Debug.LogWarning("No Audio Clip Assigned");
                return;
            }

            AudioSource source = _PoolAudioSource.Get();
            source.transform.position = position;
            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;

            source.gameObject.SetActive(true);
            source.Play();

            float clipLength;

            if (Mathf.Approximately(pitch, 0f))
            {
                clipLength = clip.length;
            }
            else
            {
                clipLength = clip.length / Mathf.Abs(pitch);
            }

            StartCoroutine(ReleaseAudioSource(source, clipLength));
        }

        private IEnumerator ReleaseAudioSource(AudioSource source, float time)
        {
            yield return new WaitForSecondsRealtime(time);
            _PoolAudioSource.Release(source);
        }
        #endregion


        #region Public Functions

        /// <summary>
        /// Plays the Sound at the give position
        /// </summary>
        /// <param name="clip">Audio Clip Reference</param>
        /// <param name="position">Vector3 position on where to play</param>
        /// <param name="volume">min 0 , max 1. If nothing is assign default is 1</param>
        /// <param name="pitch">min -3 , max +3. If nothings is assign default is 1</param>
        public void PlaySound(AudioClip clip, Vector3 position, float volume = 1, float pitch = 1)
        {
            PlaySoundHelper(clip, position, volume, pitch);
        }

        /// <summary>
        /// Plays a Random Sound from the given Audio Clip List at the give position
        /// </summary>
        /// <param name="clip">Audio Clip List Reference</param>
        /// <param name="position">Vector3 position on where to play</param>
        /// <param name="volume">min 0 , max 1. If nothing is assign default is 1</param>
        /// <param name="pitch">min -3 , max +3. If nothings is assign default is 1</param>
        public void PlayRandomSound(AudioClip[] clip, Vector3 position, float volume = 1, float pitch = 1)
        {
            if (clip == null || clip.Length <= 0)
            {
                Debug.LogWarning("No Audio Clip Assigned to the list or it is null");
                return;
            }
            PlaySoundHelper(clip[Random.Range(0, clip.Length)], position, volume, pitch);
        }
        #endregion
    }
}

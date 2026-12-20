using System.Collections;
using EasySoundManager;
using TMPro;
using UnityEngine;

public class ActiveAudioSourceDebug : MonoBehaviour
{
    [SerializeField] private EZSoundManager eZSoundManager;
    [SerializeField] private TextMeshProUGUI _activeAudioSourceText;
    [SerializeField] private TextMeshProUGUI _inActiveAudioSourceText;
    [SerializeField] private TextMeshProUGUI _TotalAudioSourceText;
    [SerializeField] private float checkRate = 0.1f;

    private int activeAudioSource;
    private int inActiveAudioSource;
    private int totalAudioSource;

    void Start()
    {
        StartCoroutine(Check());
    }

    IEnumerator Check()
    {
        yield return new WaitForSeconds(checkRate);
        totalAudioSource = eZSoundManager.transform.childCount;
        activeAudioSource = 0;
        inActiveAudioSource = 0;

        for (int i = 0; i < eZSoundManager.transform.childCount; i++)
        {
            if (eZSoundManager.transform.GetChild(i).gameObject.activeSelf) activeAudioSource++;
            else inActiveAudioSource++;
        }

        UpdateUI();
        StartCoroutine(Check());
    }

    private void UpdateUI()
    {
        _activeAudioSourceText.text = activeAudioSource.ToString();
        _inActiveAudioSourceText.text = inActiveAudioSource.ToString();
        _TotalAudioSourceText.text = totalAudioSource.ToString();
    }
}
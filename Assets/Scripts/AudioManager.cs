using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Footsteps")]
    [SerializeField] private List<AudioClip> defaultFootstepClips;
    [SerializeField] private List<AudioClip> forestFootstepClips;
    [SerializeField] private List<AudioClip> caveFootstepClips;

    [Header("Weapons")]
    [SerializeField] private List<AudioClip> revolverShotClips;
    [SerializeField] private List<AudioClip> hitmarkerClips;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource playerAudioSource;
    [SerializeField] private AudioSource environmentAudioSource;
    [SerializeField] private AudioSource weaponAudioSource;
    [SerializeField] private AudioSource hitmarkerAudioSource;

    public void PlayPlayerFootstep(string groundTag)
    {
        if (playerAudioSource.isActiveAndEnabled)
        {
            AudioClip audioClip = null;

            switch (groundTag)
            {
                case "Forest":
                    audioClip = forestFootstepClips[Random.Range(0, forestFootstepClips.Count)];
                    break;
                case "Cave":
                    audioClip = caveFootstepClips[Random.Range(0, caveFootstepClips.Count)];
                    break;
                default:
                    audioClip = defaultFootstepClips[Random.Range(0, defaultFootstepClips.Count)];
                    break;
            }

            if (audioClip != null)
            {
                playerAudioSource.clip = audioClip;
                playerAudioSource.volume = Random.Range(0.1f, 0.3f);
                playerAudioSource.pitch = Random.Range(0.8f, 1.2f);
                playerAudioSource.Play();
            }
        }
    }

    public void PlayWeaponShot()
    {
        if (weaponAudioSource.isActiveAndEnabled)
        {
            AudioClip audioClip = revolverShotClips[Random.Range(0, revolverShotClips.Count)];
            weaponAudioSource.clip = audioClip;
            weaponAudioSource.volume = Random.Range(0.3f, 0.4f);
            weaponAudioSource.pitch = Random.Range(0.8f, 1.2f);
            weaponAudioSource.Play();
        }
    }

    public void PlayHitmarker()
    {
        if (hitmarkerAudioSource.isActiveAndEnabled)
        {
            AudioClip audioClip = hitmarkerClips[Random.Range(0, hitmarkerClips.Count)];
            hitmarkerAudioSource.clip = audioClip;
            hitmarkerAudioSource.volume = Random.Range(0.1f, 0.3f);
            hitmarkerAudioSource.pitch = Random.Range(0.8f, 1.2f);
            hitmarkerAudioSource.Play();
        }
    }
    //singleton pattern
    private void Awake()
    {
        if (instance != null)
        {
            return;
        }
        instance = this;
    }


}

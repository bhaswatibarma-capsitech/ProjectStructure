using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioData", menuName = "ScriptableObjects/AudioData")]
public class AudioData : ScriptableObject
{
    [Header("Music")]
    public List<AudioClip> musicClips;

    [Header("SFX")]
    public List<AudioClip> sfxClips;
}

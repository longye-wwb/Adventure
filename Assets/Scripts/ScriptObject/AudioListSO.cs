using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "AudioList")]
public class AudioListSO : ScriptableObject
{
    public AudioClip[] BGM;
    public AudioClip PlayerAttack1;
    public AudioClip PlayerAttack2;
    public AudioClip PlayerAttack3;
    public AudioClip Interactable;
    public AudioClip Jump;
}

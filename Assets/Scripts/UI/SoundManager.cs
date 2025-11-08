using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class SoundManager : MonoBehaviour
{
    private const string PLYAER_PREFS_SOUND_EFFECTS_VOLUME = "SoundEffectsVolume";
    private const string CURRENTVOLUME = "CurrentVolume";
    public static SoundManager Instance { get; private set; }
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private AudioListSO audioClipSO;
    [SerializeField] private AudioSource BgmAudioSource;
    [SerializeField] private AudioSource FxAudioSource;
    [SerializeField] private AudioSource SignSource;
    private float volume;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        //订阅事件
        PlayerAnimation.OnAttack1 += PlayerAnimation_OnAttack1;
        PlayerAnimation.OnAttack2 += PlayerAnimation_OnAttack2;
        PlayerAnimation.OnAttack3 += PlayerAnimation_OnAttack3;
        GameInput.Instance.OnJumpAction += GameInput_OnJumpAction;
        PausePanelUI.OnSliderValueChange += PausePanelUI_OnSliderValueChange;
        //TODO:进入游戏播放BGM
        BGMPlay();
    }

    void PausePanelUI_OnSliderValueChange(float amount)
    {
        audioMixer.SetFloat(CURRENTVOLUME, amount * 100 - 80);
    }
    private void GameInput_OnJumpAction(object sender, EventArgs e)
    {
        JumpPlay();
    }

    private void PlayerAnimation_OnAttack1(object sender, EventArgs e)
    {
        FxAudioSource.clip = audioClipSO.PlayerAttack1;
        FxAudioSource.Play();
    }
    private void PlayerAnimation_OnAttack2(object sender, EventArgs e)
    {
        FxAudioSource.clip = audioClipSO.PlayerAttack2;
        FxAudioSource.Play();
    }
    private void PlayerAnimation_OnAttack3(object sender, EventArgs e)
    {
        FxAudioSource.clip = audioClipSO.PlayerAttack3;
        FxAudioSource.Play();
    }

    public void JumpPlay()
    {
        FxAudioSource.clip = audioClipSO.Jump;
        FxAudioSource.Play();
    }
    public void SignPlay()
    {
        SignSource.clip = audioClipSO.Interactable;
        SignSource.Play();
    }
    private void BGMPlay()
    {
        //TODO：根据当前场景来判断播放数组里的哪一个bgm
        BgmAudioSource.clip = audioClipSO.BGM[0];
        BgmAudioSource.Play();
    }
    public void ChangeVolume()
    {
        volume += .1f;
        if (volume > 1)
        {
            volume = 0;
        }
        PlayerPrefs.SetFloat(PLYAER_PREFS_SOUND_EFFECTS_VOLUME, volume);
        PlayerPrefs.Save();
    }

    public float GetMixerVolume()
    {
        
        audioMixer.GetFloat(CURRENTVOLUME, out volume);
        return volume;
    }
}

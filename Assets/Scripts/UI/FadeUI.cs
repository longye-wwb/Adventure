using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.UOS.Models.RemoteConfig;
using UnityEngine;
using UnityEngine.UI;

public class FadeUI : MonoBehaviour
{
    public Image background;
    public TextMeshProUGUI text;
    
    private void Start()
    {
        SceneLoader.Instance.OnFadeIn += SceneLoader_OnFadeIn;
        SceneLoader.Instance.OnFadeOut += SceneLoader_OnFadeOut;
        Hide();
    }

    private void SceneLoader_OnFadeOut(object sender, EventArgs e)
    {
        Show();
        StartCoroutine(FadeRoutine(1f, 0f));
    }

    private void SceneLoader_OnFadeIn(object sender, EventArgs e)
    {
        Show();
        StartCoroutine(FadeRoutine(0, 1));
    }
    private IEnumerator FadeRoutine(float startAlpha, float targetAlpha)
    {
        
        float timer = 0f;
        background.color = background.color = new Color(background.color.r, background.color.g, background.color.b, startAlpha);
        text.color = text.color = new Color(text.color.r, text.color.g, text.color.b, startAlpha);
        Color color = background.color;
        Color textColor = text.color;
        float duration = SceneLoader.Instance.fadeDuration;
        while (timer < duration)   
        {
            timer += Time.deltaTime;
            float progress = timer / duration;
            
            color.a = Mathf.Lerp(startAlpha, targetAlpha, progress);
            textColor.a = Mathf.Lerp(startAlpha, targetAlpha, progress);
            background.color = color;
            text.color = textColor;
            yield return null;
        }
        
        color.a = targetAlpha;
        textColor.a = targetAlpha;
        background.color = color;
        text.color = textColor;
        Hide();
    }

    private void Hide()
    {
        background.color = new Color(background.color.r, background.color.g, background.color.b, 0f);
        text.color = new Color(text.color.r, text.color.g, text.color.b, 0f);
        gameObject.SetActive(false);
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }
}

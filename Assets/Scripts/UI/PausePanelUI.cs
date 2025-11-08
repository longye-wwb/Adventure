using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PausePanelUI : MonoBehaviour
{
    public static event Action<float> OnSliderValueChange;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private Slider slider;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button backToMenuButton;

    private void Awake()
    {
        continueButton.onClick.AddListener(() =>
        {
            UIManager.Instance.ContinueGame();
        });
        backToMenuButton.onClick.AddListener(() =>
        {
            SceneLoader.Instance.BackToMenu();
            UIManager.Instance.ContinueGame();
            mainMenu.SetActive(true);
        });
    }

    private void Start()
    {
        slider.onValueChanged.AddListener(OnValueChanged);
        Hide();
    }

    private void OnValueChanged(float amount)
    {
        OnSliderValueChange?.Invoke(amount);
    }
    // 直接设置slider值的方法
    public void SetSliderValue(float value)
    {
        slider.value = value;
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}

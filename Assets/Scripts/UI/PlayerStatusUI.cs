using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PlayerStatusUI : MonoBehaviour
{
    private Character currentCharacter;
    public Image healthGreenFill;
    public Image healthRedFill;
    public Image powerYellowFill;
    private bool isRecovering;
    private void Update()
    {
        if (healthRedFill.fillAmount > healthGreenFill.fillAmount)
        {
            healthRedFill.fillAmount -= Time.deltaTime;
        }
        if (isRecovering)
        {
            float persentage = currentCharacter.currentPower / currentCharacter.maxPower;
            powerYellowFill.fillAmount = persentage;

            if (persentage >= 1)
            {
                isRecovering = false;
                return;
            }
        }
    }

    /// <summary>
    /// 接收Health的百分比
    /// </summary>
    /// <param name="percentage"></param>
    public void OnHealthChanged(float percentage)
    {
        healthGreenFill.fillAmount = percentage;
    }
    public void OnPowerChange(Character character)
    {
        isRecovering = true;
        currentCharacter = character;
    }
}

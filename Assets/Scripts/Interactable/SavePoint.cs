using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SavePoint : MonoBehaviour,IInteractable,ISaveable
{
    public static event EventHandler OnSave;
    public SpriteRenderer spriteRenderer;
    public Sprite darkSprite;
    public Sprite lightSprite;
    public bool isDone;
    public GameObject LightObject;
    private void Start()
    {
        ISaveable saveable = this;
        saveable.RegisterSaveData();
    }

    private void OnDestroy()
    {
        ISaveable saveable = this;
        saveable.UnregisterSaveData();
    }

    public void TriggerAction()
    {
    
        isDone = true;
        spriteRenderer.sprite =  isDone? lightSprite : darkSprite;
        LightObject.SetActive(true);
        //保存数据
        OnSave?.Invoke(this, EventArgs.Empty);
    }

    private void Loadset()
    {
        spriteRenderer.sprite = isDone? lightSprite : darkSprite;
        LightObject.SetActive(isDone);
    }
    public DataDefination GetDataID()
    {
        return GetComponent<DataDefination>();
    }

    public void GetSaveData(Data data)
    {
        data.boolSaveDict[GetDataID().ID] = isDone;
    }

    public void LoadData(Data data)
    {
        if (data.boolSaveDict.TryGetValue(GetDataID().ID, out bool savedValue))
        {
            isDone = savedValue;
            Loadset();
        }
    }
}

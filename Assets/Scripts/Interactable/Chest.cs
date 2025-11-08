using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour,IInteractable,ISaveable
{
    private SpriteRenderer spriteRenderer;
    public Sprite openSprite;
    public Sprite closeSprite;
    public bool isDone;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
    }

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
        if (!isDone)
        {
            OpenChest();
        }
    }

  
    private void OpenChest()
    {
        spriteRenderer.sprite = openSprite;
        isDone = true;
        this.gameObject.tag = "Untagged";
    }
    private void LoadSet()
    {
        spriteRenderer.sprite = isDone? openSprite: closeSprite;
        if (isDone)
        {
            gameObject.tag = "Untagged";
        }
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
            //因为load函数是在生命周期函数之后执行的，所以要在这里初始化
            LoadSet();
        }
    }
}

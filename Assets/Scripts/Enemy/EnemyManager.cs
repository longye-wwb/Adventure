using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public struct EnemyInfo
{
    public Enemy enemy;
    public bool isLive;
    
    public EnemyInfo(Enemy enemy, bool isLive = true)
    {
        this.enemy = enemy;
        this.isLive = isLive;
    }
}
public class EnemyManager : MonoBehaviour, ISaveable
{
    public static EnemyManager Instance{get; private set;}
    private Dictionary<string, EnemyInfo> enemyDict = new Dictionary<string, EnemyInfo>();
    private void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        ISaveable saveable = this;
        saveable.RegisterSaveData();
    }
    void OnDestroy()
    {
        ISaveable saveable = this;
        saveable.UnregisterSaveData();
    }
    public void UpdateEnemyDict(string id, Enemy enemy, bool isLive = true)
    {
        if (!enemyDict.ContainsKey(id))
        {
            enemyDict.Add(id, new EnemyInfo(enemy, isLive));
        }
        else
        {
            enemyDict[id] = new EnemyInfo(enemy, isLive);
        }
        Debug.Log(enemyDict.Count);
    }
    public DataDefination GetDataID()
    {
        return GetComponent<DataDefination>();
    }

    public void GetSaveData(Data data)
    {
        foreach (var enemyInfo in enemyDict)
        {
            //没有键值对会自己创建
            data.boolSaveDict[enemyInfo.Key] = enemyInfo.Value.isLive;
        }
    }

    public void LoadData(Data data)
    {
        foreach (var enemyInfo in enemyDict)
        {
            if (data.boolSaveDict.ContainsKey(enemyInfo.Key))
            {//先判断当前场景是否存在，如果存在再执行
                if (enemyInfo.Value.enemy &&  enemyInfo.Value.enemy.gameObject.activeInHierarchy)
                {//如果字典中为false
                    if (!data.boolSaveDict[enemyInfo.Key])
                    {//销毁
                        Destroy(enemyInfo.Value.enemy.gameObject);
                    }//不是false的就正常出生
                }
            }
        }
    }
}

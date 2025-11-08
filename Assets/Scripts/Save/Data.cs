using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Data
{
    public string sceneToSave;
    //注 v3没法被序列化保存
    public Dictionary<string,SerializeVector3> characterPosDict = new Dictionary<string, SerializeVector3>();
    public Dictionary<string,float> floatSaveDict = new Dictionary<string, float>();//所有float都存在这里面
    public Dictionary<string,bool> boolSaveDict = new Dictionary<string, bool>();//所有float都存在这里面
    //工厂模式
    public void SaveGameScene(GameSceneSO sceneSo)
    {
        sceneToSave = JsonUtility.ToJson(sceneSo);//这个内置方法可以把所有Object对象转为json字符串
    }

    public GameSceneSO GetGameScene()
    {
        var newScene = ScriptableObject.CreateInstance<GameSceneSO>();
        JsonUtility.FromJsonOverwrite(sceneToSave,newScene);
        return newScene;
    }
    
}
public class SerializeVector3
{
    public float x, y, z;

    public SerializeVector3()
    { }

    public SerializeVector3(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public SerializeVector3(Vector3 pos)
    {
        this.x = pos.x;
        this.y = pos.y;
        this.z = pos.z;
    }

    public Vector3 ToVector3()
    {
        return new Vector3(x, y, z);
    }
}
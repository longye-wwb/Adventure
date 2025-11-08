using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISaveable
{
    DataDefination GetDataID();
    void RegisterSaveData() => DataManager.Instance.RegisterSaveData(this);
    //物体消失场景卸载等需要取消
    void UnregisterSaveData() => DataManager.Instance.UnRegisterSaveData(this);
    void GetSaveData(Data data);//传递数据
    void LoadData(Data data);
}

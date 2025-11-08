using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//这个事件如果不用SO写 应该在SceneLoader里使用他的单例 订阅函数
public class Teleport : MonoBehaviour,IInteractable
{
    public Vector3 targetPosition;
    public SceneLoaderEventSO eventSO;
    public GameSceneSO sceneToGo;
    public void TriggerAction()
    {
        DataManager.Instance.isLoad = false;
        eventSO.RaiseOnLoadRequest(sceneToGo,targetPosition,true);
    }
}

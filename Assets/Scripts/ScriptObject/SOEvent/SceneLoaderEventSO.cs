using System;
using UnityEngine;
[CreateAssetMenu(fileName = "SceneLoaderEvent", menuName = "Scene Loader Event")]
public class SceneLoaderEventSO : ScriptableObject
{
    public Action<GameSceneSO,Vector3,bool> OnLoadRequest;

    public void RaiseOnLoadRequest(GameSceneSO sceneSO, Vector3 pos, bool loading)
    {
        OnLoadRequest?.Invoke(sceneSO, pos,loading);
    }
}   

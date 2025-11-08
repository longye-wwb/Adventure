using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private const string BOUND = "Bound";
    private CinemachineConfiner confiner2D;
    public CinemachineImpulseSource impulseSource;
    
    private void Awake()
    {
        confiner2D = GetComponent<CinemachineConfiner>();
    }

    private void OnEnable()
    {
        Character.OnCameraShake += Character_OnCameraShake;
    }

    private void Character_OnCameraShake(object sender, EventArgs e)
    {
        impulseSource.GenerateImpulse();
    }

    private void Start()
    {
        SceneLoader.Instance.OnAfterSceneLoad += SceneLoader_OnAfterSceneLoad;
    }

    private void SceneLoader_OnAfterSceneLoad(GameSceneSO obj)
    {
        GetNewCameraBounds();
    }

    private void GetNewCameraBounds()
    {
        GameObject obj = GameObject.FindGameObjectWithTag(BOUND);
        if (obj == null)
        {
            return;
        }
        confiner2D.m_BoundingShape2D = obj.GetComponent<Collider2D>();
        confiner2D.InvalidatePathCache();
    }
}

using UnityEngine;
using UnityEngine.AddressableAssets;

[CreateAssetMenu(menuName = "Game Scene")]
public class GameSceneSO : ScriptableObject
{
   public SceneType sceneType;
   public AssetReference sceneReference;
}

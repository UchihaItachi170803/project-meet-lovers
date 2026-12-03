using UnityEngine;

[CreateAssetMenu()]
public class ScriptableData : ScriptableObject
{
    public int itemId;
    public string itemName;
    public Sprite icon;
    public int maxStacksize;
    public GameObject prefab;
    public GameObject handItemPrefab;


}

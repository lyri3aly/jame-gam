using UnityEngine;

/// Base SO for any pickable items
public class ItemSO : ScriptableObject
{
        public string Name;
        public Sprite Icon;
        public GameObject Prefab;
}
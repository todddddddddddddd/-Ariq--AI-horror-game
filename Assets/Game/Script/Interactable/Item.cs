using UnityEngine;

public class Item : MonoBehaviour, IInteractable, IPickable
{
    [SerializeField] private ItemData _itemData;
    public string Name => _itemData.Name;

    public void Interact()
    {
        Pickup();
    }

    public void Pickup()
    {
        
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

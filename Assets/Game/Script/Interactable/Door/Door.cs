using UnityEngine;
using UnityEngine.Events;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] protected string _name;
    public string Name => _name;

    [SerializeField] protected Transform _doorTransform;
    [SerializeField] protected float _duration = 1f;
    [SerializeField] protected bool _isLocked;
    [SerializeField] string _keyID;
    protected bool _isAnimating;
    protected bool _isOpen;
    public bool IsAnimating => _isAnimating;

    protected Coroutine _animatingDoorCoroutine;
    
    public UnityEvent OnDoorOpen;
    public UnityEvent OnDoorClose;
    public UnityEvent OnOpenLockedDoor;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact(PlayerCharacter character)
    {
        if (_isLocked == true)
        {
            bool hasKey = character.Inventory.CheckItem(_keyID);
            if (hasKey == true)
            {
                _isLocked = false;
                Open();
            }
            else
            {
                OnOpenLockedDoor?.Invoke();
            }
        }
        else
        {
            if (_isOpen == true)
            {
                Close();
            }
            else
            {
                Open();
            }
        }
    }

    public virtual void Open()
    {
        _isOpen = true;
        OnDoorOpen?.Invoke();
    }

    public virtual void Close()
    {
        _isOpen = false;
        OnDoorClose?.Invoke();
    }
}

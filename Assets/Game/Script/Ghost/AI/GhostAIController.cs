using System.Collections;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
 
public class GhostAIController : MonoBehaviour
{
    
    [SerializeField]
    private BehaviorGraphAgent _behaviorGraphAgent;
    [SerializeField]
    private NavMeshAgent _navMeshAgent;
    [SerializeField]
    private PlayerCharacter _target;

    [SerializeField] private GameObject _player;
    [SerializeField]
    private SightPerception _sightPerception;

    public UnityEvent OnDespawn;
 
    
    public BehaviorGraphAgent BehaviorGraphAgent => _behaviorGraphAgent;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;    
    public PlayerCharacter Target => _target;
    public SightPerception SightPerception => _sightPerception;

    private void Update()
    {   
        Debug.Log($"Target: {_player.transform.position}");
        Debug.Log($"Last Seen: {_sightPerception.LastSeenPosition}");
        Debug.Log($"Destination: {_navMeshAgent.destination}");

        Debug.Log($"CanSeePlayer: {_sightPerception.CanSeePlayer}");
        Debug.Log($"IsHiding: {_target.IsHiding}");
    }
    public void Despawn()
    {
        StartCoroutine(DespawnAfterEndOfFrame());
    }

    private IEnumerator DespawnAfterEndOfFrame()
    {
        if(_behaviorGraphAgent != null)
        {
            _behaviorGraphAgent.SetVariableValue("CanSeeTarget", false);
            _behaviorGraphAgent.enabled = false;
        }
        
        if(_navMeshAgent != null && _navMeshAgent.isOnNavMesh == true)
        {
            _navMeshAgent.ResetPath();
            _navMeshAgent.enabled = false;
        }

        OnDespawn?.Invoke();
        yield return new WaitForEndOfFrame();

        gameObject.SetActive(false);
    }

    public bool Attack()
    {
        if (_target == null || _target.IsHiding) return false;
        if (!_sightPerception.CanSeePlayer || !_sightPerception.PlayerInAttackRange) return false;

        _target.Die();
        return true;
    }
}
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
         Debug.Log(
        $"Agent Enabled: {_navMeshAgent.enabled} | " +
        $"Active: {_navMeshAgent.isActiveAndEnabled} | " +
        $"On NavMesh: {_navMeshAgent.isOnNavMesh} | " +
        $"Has Path: {_navMeshAgent.hasPath} | " +
        $"Path Pending: {_navMeshAgent.pathPending}"+

        $"Agent Position: {_navMeshAgent.transform.position}\n" +
        $"Path Status: {_navMeshAgent.pathStatus}"
    );

    

    if (_navMeshAgent.isOnNavMesh)
    {
        Debug.Log($"Destination: {_navMeshAgent.destination}");
    }
    else
    {
        Debug.LogWarning("GHOST AGENT IS NOT ON NAVMESH!");
    }

    Debug.Log($"Ghost Position: {transform.position}");
    Debug.Log($"Last Seen: {_sightPerception.LastSeenPosition}");
    }
    public void Despawn()
    {
        Debug.Log("DESPAWN METHOD CALLED!");
        StartCoroutine(DespawnAfterEndOfFrame());
    }

    private IEnumerator DespawnAfterEndOfFrame()
    {
        Debug.Log("Despawn Coroutine Started");
        if(_behaviorGraphAgent != null)
        {
            _behaviorGraphAgent.SetVariableValue("CanSeeTarget", false);
            _behaviorGraphAgent.enabled = false;
        }
        
        if(_navMeshAgent != null && _navMeshAgent.isOnNavMesh == true)
        {
            _navMeshAgent.ResetPath();
            _navMeshAgent.enabled = false;
            Debug.Log("NavMeshAgent Disabled!");
        }

        OnDespawn?.Invoke();
        yield return new WaitForEndOfFrame();

        Debug.Log("Ghost GameObject Disabled!");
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
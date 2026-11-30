using UnityEngine;
using System.Collections.Generic;

//TODO: Implement QuadTree for faster collision detection
public class CollisionManager : MonoBehaviour
{
    public static CollisionManager Instance { get { return _instance; } }
    private static CollisionManager _instance;


    private HashSet<Collider> _colliders;
    private HashSet<CollisionEvent> _events;


    //Used to expose data in _colliders and _events to the Unity Inspector for testing
    [SerializeField] private List<Collider> _activeColliders;
    [SerializeField] private List<string> _eventNames;
    [SerializeField] private List<float> _eventRuntimes;


    //----------------------------------------------- Unity Callbacks ------------------------------------------------//

    public void Awake()
    {
        _instance = this;

        _colliders = new HashSet<Collider>();
        _events = new HashSet<CollisionEvent>();

        _activeColliders = new List<Collider>();
        _eventNames = new List<string>();
        _eventRuntimes = new List<float>();
    }

    public void FixedUpdate()
    {
        CheckNewCollisions();
        RunEvents();
        UpdateInspectorLists();
    }

    //----------------------------------------------- Public Functions -----------------------------------------------//

    public void AddCollider(Collider collider)
    {
        _colliders.Add(collider);
    }

    public void RemoveCollider(Collider collider)
    {
        _colliders.Remove(collider);
    }

    public void AddEvent(CollisionEvent Event)
    {
        _events.Add(Event);
    }

    //----------------------------------------------- Private Functions ----------------------------------------------//

    private void CheckNewCollisions()
    {
        //Cycle through all colliders with CollisionBehaviors
        foreach (Collider callee in _colliders)
        {
            ColliderBehavior behavior;
            bool nullBehavior = !callee.TryGetComponent<ColliderBehavior>(out behavior);

            //Skip to next
            if (nullBehavior)
                continue;

            //Cycle through all potential callers
            foreach (Collider caller in _colliders)
            {
                //Ignore self-collision
                if (caller == callee)
                    continue;

                if (callee.Contains(caller))
                    AddEvent(new CollisionEvent(behavior, callee, caller));
            }
        }
    }

    private void RunEvents()
    {
        //Used to update _events externally while looping through _events to prevent container errors
        HashSet<CollisionEvent> updatedEvents = new HashSet<CollisionEvent>();

        //Run all events in _events
        foreach (CollisionEvent Event in _events)
        {
            Collider callee = Event.Callee;
            Collider caller = Event.Caller;

            //Remove event if either collider was destroyed before OnExit was called
            if (callee == null || caller == null)
                continue;

            bool ending = !callee.Contains(caller);      //Check state before event is invoked

            //Run event
            Event.Behavior.Invoke(callee, caller);

            //Don't add events that ended
            if (!ending)
                updatedEvents.Add(Event);
        }
        
        //Update _events last
        _events = updatedEvents;
    }

    private void UpdateInspectorLists()
    {
        //Reinitialize lists
        _activeColliders.Clear();
        _eventNames.Clear();
        _eventRuntimes.Clear();

        //Populate _collidersList
        foreach (Collider collider in _colliders)
            _activeColliders.Add(collider);

        //Populate _eventNames and _eventRuntimes in parallel
        foreach (var _event in _events)
        {
            string name = _event.Callee.name + " -> " + _event.Caller.name;

            _eventNames.Add(name);
        }
    }
}
using System;
using UnityEngine;

#nullable enable

public class CollisionEvent : IEquatable<CollisionEvent>
{
    public ColliderBehavior Behavior { get; private set; }

    public Collider Callee { get; private set; }

    public Collider Caller { get; private set; }

    public float Runtime { get; private set; }


    public CollisionEvent(ColliderBehavior behavior, Collider callee, Collider caller)
    {
        Behavior = behavior;
        Callee = callee;
        Caller = caller;
        Runtime = 0f;
    }

    public void Update()
    {
        Behavior.Invoke(Callee, Caller);
        Runtime += Time.fixedDeltaTime;
    }

    //Override class equality definitions to prevent duplicate events with
    //unique references from being added to the Collision Manager.
    public bool Equals(CollisionEvent? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return (this.Callee == other.Callee && this.Caller == other.Caller && this.Behavior == other.Behavior);
    }

    public override bool Equals(object? obj) => Equals(obj as CollisionEvent);

    public override int GetHashCode() => HashCode.Combine(Behavior, Callee, Caller);

    public static bool operator ==(CollisionEvent? left, CollisionEvent? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(CollisionEvent? left, CollisionEvent? right) =>
        !(left == right);
}
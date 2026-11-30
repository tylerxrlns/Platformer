using UnityEngine;

public class Push : MonoBehaviour
{
    //----------------------------------------------- Unity Callbacks ------------------------------------------------//

    public void OnCollisionEnter2D(Collision2D collision)
    {
        PushCollider(GetComponent<Collider2D>(), collision.collider);
    }

    public void OnCollisionStay2D(Collision2D collision)
    {
        PushCollider(GetComponent<Collider2D>(), collision.collider);
    }

    public void OnCollisionExit2D(Collision2D collision)
    {
        PushCollider(GetComponent<Collider2D>(), collision.collider);
    }

    //----------------------------------------------- Private Functions ----------------------------------------------//

    private void PushCollider(Collider2D callee, Collider2D caller)
    {
        //Check for containment

        //Get MTV
        ColliderDistance2D distance = caller.Distance(callee);  //normal of distance points from callee to caller
        Vector2 translation = distance.normal * distance.distance;

        //Push caller away by MTV
        caller.transform.Translate(translation);
    }

    /*
    private void PushCollider(Collider callee, Collider caller)
    {
        Vector2[] axes = { Vector2.up, Vector2.right }; //All colliders will be axis-aligned, so we only need the up and right world axes

        Vector2 minOverlapAxis = Vector2.zero;
        float minOverlap = float.MaxValue;

        //Create projections of both colliders for every axis and check for min overlap
        foreach (Vector2 axis in axes)
        {
            Vector2 calleeProj, callerProj;       //x value is min, y value is max

            calleeProj = Collider.GetProjectionAlongAxis(callee.Vertices, axis);
            callerProj = Collider.GetProjectionAlongAxis(caller.Vertices, axis);

            //The overlap of two ranges is max(0, min(end1, end2) - max(start1, start2))
            float overlap = Mathf.Max(0, Mathf.Min(calleeProj.y, callerProj.y) - Mathf.Max(calleeProj.x, callerProj.x));

            //Exit function if colliders aren't intersecting
            if (overlap == 0)
                return;

            if (overlap < minOverlap)
            {
                minOverlap = overlap;
                minOverlapAxis = axis;
            }
        }

        Vector2 calleeToCallerRay = (Vector2)(caller.transform.position - callee.transform.position);
        float pushDirection = Mathf.Sign(Vector2.Dot(calleeToCallerRay, minOverlapAxis));   //used to push caller in the correct direction along axis, away from the center of callee

        //Push away caller along cardinal axis
        Vector2 translation = minOverlapAxis * minOverlap * pushDirection;
        caller.transform.Translate(translation);
    }
    */
}
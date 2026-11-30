using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class Collider : MonoBehaviour
{
    public Vector2[] Vertices   //convert local space vertices to world space
    {
        get
        {
            Vector2[] result = _vertices[..];   //copy _vertices to result by value
            
            for (int i = 0; i < result.Length; i++)
            {
                Transform sprite = transform.Find("Sprite");

                if (sprite)
                    result[i] *= transform.Find("Sprite").localScale;   //Scale vertex to sprite size

                result[i] = transform.localToWorldMatrix.MultiplyPoint3x4(result[i]); //scale vertex to world scale
            }

            return result;
        }
    }
    [SerializeField] private Vector2[] _vertices;    //vertices in local space


    //----------------------------------------------- Unity Callbacks ------------------------------------------------//

    public void Awake()
    {
        CollisionManager.Instance.AddCollider(this);
    }

    public void OnDestroy()
    {
        CollisionManager.Instance.RemoveCollider(this);
    }

    //----------------------------------------------- Public Functions -----------------------------------------------//

    /// <summary>
    /// Checks to see if colliders are overlapping.
    /// </summary>
    public bool Contains(Collider collider)
    {
        Vector2[] axes = { Vector2.up, Vector2.right }; //All colliders will be axis-aligned, so we only need the up and right world axes

        //Create projections of both colliders along every axis and check for overlap
        foreach (Vector2 axis in axes)
        {
            Vector2 proj, colliderProj;   //x is min, y is max

            proj = GetProjectionAlongAxis(this.Vertices, axis);
            colliderProj = GetProjectionAlongAxis(collider.Vertices, axis);

            //The overlap of two ranges is max(0, min(end1, end2) - max(start1, start2))
            float overlap = Mathf.Max(0, Mathf.Min(proj.y, colliderProj.y) - Mathf.Max(proj.x, colliderProj.x));

            //If there's an axis that the colliders don't overlap on return false
            if (overlap == 0)
                return false;
        }

        return true;
    }

    /// <summary>
    /// Return x value is projection min, y value is projection max.
    /// </summary>
    public static Vector2 GetProjectionAlongAxis(Vector2[] vertices, Vector2 axis)
    {
        Vector2 proj = new Vector2(float.MaxValue, float.MinValue);     //x is min, y is max

        foreach (Vector2 vertex in vertices)
        {
            float vertexProj = Vector2.Dot(vertex, axis);

            if (vertexProj < proj.x)
                proj.x = vertexProj;

            if (vertexProj > proj.y)
                proj.y = vertexProj;
        }

        return proj;
    }
}

[CustomEditor(typeof(Collider))]
public class ColliderEditor : Editor
{
    private void OnSceneGUI()
    {
        Collider collider = (Collider)target;

        Handles.color = Color.limeGreen;

        for (int i = 1; i <= collider.Vertices.Length; i++)
            if (i == collider.Vertices.Length)
                Handles.DrawLine(collider.Vertices[0], collider.Vertices[i - 1]);
            else
                Handles.DrawLine(collider.Vertices[i], collider.Vertices[i - 1]);

        Handles.Slider(
            (Vector3)collider.Vertices[0],
            Vector3.up
            );
    }
}
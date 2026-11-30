using UnityEngine;

public class Player : MonoBehaviour
{
    //State machine state instances
    public PlayerState Grounded { get; private set; }
    public PlayerState Idle { get; private set; }
    public PlayerState Walk { get; private set; }
    public PlayerState GroundDash { get; private set; }

    //Movement variables
    public Vector2 Velocity { get; private set; }

    [SerializeField] private float _speed;
    [SerializeField] private float _fallSpeed;
    [SerializeField] private float _jumpSpeed;
}
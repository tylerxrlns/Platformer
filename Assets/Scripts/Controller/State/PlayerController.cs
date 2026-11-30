using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Vector2 _velocity;

    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jumpSpeed;
    [SerializeField] private float _fallSpeed;

    [SerializeField] private bool _isGrounded;


    //----------------------------------------------- Unity Callbacks ------------------------------------------------//

    public void FixedUpdate()
    {
        CheckGroundedState();
        UpdateVelocity();
        transform.Translate(_velocity * Time.fixedDeltaTime);
    }

    //----------------------------------------------- Private Functions ----------------------------------------------//

    private void CheckGroundedState()
    {
        List<ContactPoint2D> contacts = new List<ContactPoint2D>();
        GetComponent<Collider2D>().GetContacts(contacts);

        foreach (ContactPoint2D contact in contacts)
        {
            //Triggers don't have rigidbody
            if (contact.collider.isTrigger)
                continue;

            //Ground is static body type
            if (contact.rigidbody.bodyType != RigidbodyType2D.Static)
                continue;

            //Check if collider is pushing in the up direction; If so, then grounded
            float dot = Vector2.Dot(contact.normal, Vector2.up);
            float clamp = 0.2f;

            if (dot >= clamp)
            {
                _isGrounded = true;
                return;
            }
        }

        _isGrounded = false;
    }

    public void Grounded()
    {

    }

    private void UpdateVelocity()
    {
        //Handle _velocity.x calculation
        _velocity.x = InputManager.Instance.LeftStick.x * _moveSpeed;

        //Handle _velocity.y calculation
        if (InputManager.Instance.ButtonS && _isGrounded)
            _velocity.y = _jumpSpeed;
        else if (_isGrounded)
            _velocity.y = 0f;
        else
            _velocity.y -= _fallSpeed * Time.fixedDeltaTime;
    }
}
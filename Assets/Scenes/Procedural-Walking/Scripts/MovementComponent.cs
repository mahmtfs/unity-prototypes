using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Procedural_Walking
{
    public class MovementComponent: MonoBehaviour
    {
        [SerializeField] private Transform _groundCheckTransform;
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private float _movementSpeed = 5f;
        [SerializeField] private float _rotationSpeed = 100f;
        [SerializeField] private float _groundCheckDistance = 0.5f;
        [SerializeField] private LayerMask _groundMask;
        private Vector3 _moveDirection = Vector3.zero;

        private float moveZ;
        private float moveX;

        private bool isGrounded = true;

        void Update()
        {
            HandleInput();
        }

        void LateUpdate()
        {
            HandleGravity();
        }

        void FixedUpdate()
        {
            if (Physics.Raycast(_groundCheckTransform.position, Vector3.down, _groundCheckDistance, _groundMask)){
                isGrounded = true;
            }
            else
            {
                isGrounded = false;
            }
        }

        void HandleInput()
        {
            moveZ = Keyboard.current.wKey.isPressed ? 1 : (Keyboard.current.sKey.isPressed ? -1 : 0);
            moveX = Keyboard.current.aKey.isPressed ? -1 : (Keyboard.current.dKey.isPressed ? 1 : 0);

            _moveDirection = (transform.forward * moveZ + transform.right * moveX).normalized;

            if (_moveDirection.magnitude > 0)
            {
                _rigidbody.linearVelocity = _moveDirection * _movementSpeed;
            }
            else
            {
                _rigidbody.linearVelocity = Vector3.zero;
            }
            
            float mouseX = Mouse.current.delta.x.ReadValue();
            if (Time.timeScale != 0f)
            {
                transform.Rotate(Vector3.up, mouseX * _rotationSpeed * Time.deltaTime / Time.timeScale);
            }

            bool speedUp = Keyboard.current.leftShiftKey.isPressed;
            if (speedUp)
            {
                Time.timeScale = 2f;
            }
            else
            {
                Time.timeScale = 1f;
            }
        }

        void HandleGravity()
        {
            if (!isGrounded)
            {
                Vector3 currentVelocity = _rigidbody.linearVelocity;
                _rigidbody.linearVelocity = new Vector3(currentVelocity.x,
                                                        -9.81f,
                                                        currentVelocity.z);
            }
        }

        public Vector3 GetMoveDirection()
        {
            return _moveDirection;
        }

        public bool IsMoving()
        {
            return _moveDirection.magnitude > 0f;
        }

        public bool IsMovingBackwards()
        {
            return moveZ < 0;
        }

        public LayerMask GetGroundMask()
        {
            return _groundMask;
        }

        public bool IsGrounded()
        {
            return isGrounded;
        }
    }
}

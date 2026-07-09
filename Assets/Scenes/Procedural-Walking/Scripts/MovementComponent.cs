using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Procedural_Walking
{
    public class MovementComponent: MonoBehaviour
    {
        public Rigidbody _rigidbody;
        public float _movementSpeed = 5f;
        public float _rotationSpeed = 100f;

        public Vector3 _moveDirection = Vector3.zero;

        void Update()
        {
            HandleInput();
        }

        void HandleInput()
        {
            float moveZ = Keyboard.current.wKey.isPressed ? 1 : (Keyboard.current.sKey.isPressed ? -1 : 0);
            float moveX = Keyboard.current.aKey.isPressed ? -1 : (Keyboard.current.dKey.isPressed ? 1 : 0);
            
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
    }
}

using System;
using Unity.VisualScripting;
using UnityEngine;

namespace Procedural_Walking
{
    public class FootstepController : MonoBehaviour
    {
        [SerializeField] private MovementComponent _movementComponent;
        [SerializeField] private Transform _rightFootTarget;
        [SerializeField] private Transform _leftFootTarget;

        [SerializeField] private float _footDistance = 0.2f;
        [SerializeField] private float _footstepLength = 0.5f;
        [SerializeField] private float _footstepHeight = 0.3f;
        [SerializeField] private float _footstepDuration = 1f;

        private enum Foot { Left, Right };
        private Foot _currentFoot = Foot.Left;
        private float _footstepEndTime = 0f;
        private float _footstepElapsed = 0f;
        private Vector3 _footstepStartPosition = Vector3.zero;

        void Update()
        {
            if (_movementComponent.IsMoving())
            {
                if (_footstepEndTime < Time.time)
                {
                    _footstepEndTime = Time.time + _footstepDuration;
                    _footstepElapsed = 0f;
                    
                    if (_currentFoot == Foot.Left)
                    {
                        _currentFoot = Foot.Right;
                        _footstepStartPosition = _rightFootTarget.position;
                    }
                    else 
                    {
                        _currentFoot = Foot.Left;
                        _footstepStartPosition = _leftFootTarget.position;
                    }
                }
                _footstepElapsed += Time.deltaTime;
            }
        }

        void FixedUpdate()
        {
            if (_movementComponent.IsMoving())
            {
                if (Physics.Raycast(GetFootstepRaycastPoint(), Vector3.down, out RaycastHit hit, 100f, _movementComponent.GetGroundMask()))
                {
                    float t = _footstepElapsed / _footstepDuration;
                    Vector3 deltaPosition = Vector3.Lerp(_footstepStartPosition, hit.point, t);
                    if (_currentFoot == Foot.Right)
                    {   
                        _rightFootTarget.position = new Vector3(deltaPosition.x, 
                                                                hit.point.y + Mathf.Sin(Mathf.PI * t) * _footstepHeight,
                                                                deltaPosition.z);
                    }
                    else
                    {
                        _leftFootTarget.position = new Vector3(deltaPosition.x, 
                                                               hit.point.y + Mathf.Sin(Mathf.PI * t) * _footstepHeight,
                                                               deltaPosition.z);
                    }
                }
                _rightFootTarget.rotation = Quaternion.Euler(new Vector3(_rightFootTarget.eulerAngles.x, 
                                                                    transform.eulerAngles.y, 
                                                                    _rightFootTarget.eulerAngles.z));
                _leftFootTarget.rotation = Quaternion.Euler(new Vector3(_leftFootTarget.eulerAngles.x, 
                                                                    transform.eulerAngles.y, 
                                                                    _leftFootTarget.eulerAngles.z));
            }
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Vector3 lineStart = transform.position + Vector3.up * 0.1f;
            Gizmos.DrawLine(lineStart, lineStart + _movementComponent.GetMoveDirection() * _footstepLength);
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(GetFootstepRaycastPoint(), 0.1f);
        }

        Vector3 GetFootstepRaycastPoint()
        {
            float footDirection = _currentFoot == Foot.Right ? -1f : 1f;
            if (_movementComponent.IsMovingBackwards()) footDirection *= -1f;
            Vector3 middleLine = _movementComponent.GetMoveDirection();
            Vector3 perpendicularLine = Vector3.Cross(middleLine, Vector3.up).normalized;
            Vector3 pointPosition = transform.position + _movementComponent.GetMoveDirection() * _footstepLength + perpendicularLine * _footDistance * footDirection;
            Vector3 adjustedPointPosition = new Vector3(pointPosition.x, pointPosition.y + 1f, pointPosition.z);
            return adjustedPointPosition;
        }
    }
}

using System;
using UnityEngine;

namespace Procedural_Walking
{
    public class FootstepController : MonoBehaviour
    {
        [SerializeField] private MovementComponent _movementComponent;
        [SerializeField] private Transform _rightFootRef;
        [SerializeField] private Transform _leftFootRef;
        [SerializeField] private Transform _rightFootTarget;
        [SerializeField] private Transform _leftFootTarget;
        [SerializeField] private Transform _rightFootRaycastOrigin;
        [SerializeField] private Transform _leftFootRaycastOrigin;
        [SerializeField] private float _footGroundOffset = 0.1f;
        [SerializeField] private float _minSpeedThreshold = 0.001f;
        [SerializeField] private float _footstepSpeedMultiplier = 1.5f;
        [SerializeField] private float _footstepDistance = 0.3f;
        [SerializeField] private float _minFootstepDistance = 0.15f;
        [SerializeField] private float _footstepHeight = 0.05f;
        [SerializeField] private float _raycastDistance = 2f;
        [SerializeField] [Range(0, 90)] private float _raycastAngle = 30;
        [SerializeField] private LayerMask _groundMask;

        [Serializable]
        class Footstep
        {
            public bool inProgress = false;
            public RaycastHit footGroundHit;
            public float interpolationTime = 0f;
            public Vector3 currentPosition;
            public Vector3 targetPosition;
            public Vector3 targetAngles;
        }

        private enum Foot
        {
            Right,
            Left
        }

        private Vector3 _raycastDirection;
        private Footstep _rightFootstep = new Footstep();
        private Footstep _leftFootstep = new Footstep();
        private float _speedRatio;
        private Foot _currentFoot = Foot.Right;
        private bool _firstStep = true;

        void Start()
        {
            _rightFootstep.currentPosition = _rightFootTarget.position;
            _rightFootstep.targetPosition = _rightFootstep.currentPosition;
            _leftFootstep.currentPosition = _leftFootTarget.position;
            _leftFootstep.targetPosition = _leftFootstep.currentPosition;
        }

        void Update()
        {
            _speedRatio = Vector3.Magnitude(_movementComponent._rigidbody.linearVelocity) / _movementComponent._movementSpeed;
            if (_speedRatio <= _minSpeedThreshold)
            {
                _speedRatio = 0f;
            }
            
            HandleRaycastDirection();
            HandleFootsteps();
        }

        void FixedUpdate()
        {
            UpdateFootstep(Foot.Right);
            UpdateFootstep(Foot.Left);
        }

        void HandleRaycastDirection()
        {
            Vector3 rightVector = Vector3.Cross(Vector3.up, _movementComponent._moveDirection).normalized;
            Quaternion _raycastRotation = Quaternion.AngleAxis(_raycastAngle * _speedRatio, -rightVector);
            _raycastDirection = _raycastRotation * -Vector3.up;
        }

        void HandleFootsteps()
        {
            if (Vector3.Magnitude(_movementComponent._rigidbody.linearVelocity) == 0f)
            {
                _firstStep = true;
                HandleFootstep(Foot.Right);
                HandleFootstep(Foot.Left);
            }
            else{
                switch (_currentFoot)
                {
                    case Foot.Right:
                        HandleFootstep(Foot.Right);
                        break;
                    case Foot.Left:
                        HandleFootstep(Foot.Left);
                        break;
                }
            }
        }

        void HandleFootstep(Foot foot)
        {
            Footstep footstep = null;
            Transform footTarget = null;
            switch (foot)
            {
                case Foot.Right:
                    footstep = _rightFootstep;
                    footTarget = _rightFootTarget;
                    break;
                case Foot.Left:
                    footstep = _leftFootstep;
                    footTarget = _leftFootTarget;
                    break;
            }

            if (footstep.inProgress)
            {
                footstep.interpolationTime += Time.deltaTime * _movementComponent._movementSpeed * _footstepSpeedMultiplier;
                Vector3 updatedPosition = Vector3.Lerp(footstep.currentPosition, footstep.targetPosition, footstep.interpolationTime);
                updatedPosition.y += Mathf.Clamp(Mathf.Sin(footstep.interpolationTime * Mathf.PI) * _footstepHeight, 0f, _footstepHeight);
                footTarget.position = updatedPosition;
                
                footTarget.rotation = Quaternion.Slerp(footTarget.rotation, Quaternion.Euler(footstep.targetAngles), footstep.interpolationTime);
                
                if (footstep.interpolationTime >= 1f)
                {
                    footstep.inProgress = false;
                    footstep.interpolationTime = 0f;
                    footstep.currentPosition = footstep.targetPosition;
                }
            }
        }

        void UpdateFootstep(Foot foot)
        {
            Transform footRaycastOrigin = null;
            Transform footRef = null;
            Footstep footstep = null;
            Transform footTarget = null;
            switch (foot)
            {
                case Foot.Right:
                    footRaycastOrigin = _rightFootRaycastOrigin;
                    footRef = _rightFootRef;
                    footstep = _rightFootstep;
                    footTarget = _rightFootTarget;
                    break;
                case Foot.Left:
                    footRaycastOrigin = _leftFootRaycastOrigin;
                    footRef = _leftFootRef;
                    footstep = _leftFootstep;
                    footTarget = _leftFootTarget;
                    break;
            }

            if (Physics.Raycast(footRaycastOrigin.position, _raycastDirection, out footstep.footGroundHit, _raycastDistance, _groundMask))
            {
                Vector3 hitPoint = footstep.footGroundHit.point;
                float clampedFootstepDistance = Mathf.Clamp(_footstepDistance * _speedRatio, _minFootstepDistance, _footstepDistance);
                float finalDistance;
                if (_firstStep)
                {
                    finalDistance = clampedFootstepDistance /= 2f;
                }
                else
                {
                    finalDistance = clampedFootstepDistance;
                }
                if (Vector3.Distance(hitPoint, footRef.position) > finalDistance)
                {
                    _firstStep = false;
                    if (!footstep.inProgress){
                        footstep.inProgress = true;
                        footstep.targetPosition = new Vector3(hitPoint.x, hitPoint.y + _footGroundOffset, hitPoint.z);
                        Vector3 currentAngles = footTarget.eulerAngles;
                        footstep.targetAngles = new Vector3(currentAngles.x, transform.eulerAngles.y, currentAngles.z);
                        SwapFoot();
                    }
                }
            }
        }

        void SwapFoot()
        {
            switch (_currentFoot)
            {
                case Foot.Right:
                    _currentFoot = Foot.Left;
                    break;
                case Foot.Left:
                    _currentFoot = Foot.Right;
                    break;
            }
        }

        void OnDrawGizmos()
        {
            Debug.DrawLine(_rightFootRaycastOrigin.position, _rightFootstep.footGroundHit.point, Color.red);
            Debug.DrawLine(_leftFootRaycastOrigin.position, _leftFootstep.footGroundHit.point, Color.red);
        }
    }
}

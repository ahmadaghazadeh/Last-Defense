using System;
using UnityEngine;

namespace LastDefense.TowerDefense
{
    [DisallowMultipleComponent]
    public class PathFollower : MonoBehaviour
    {
        [SerializeField] float moveSpeed = 1.4f;
        [SerializeField] float maxLateralOffset = 0.9f;

        Transform[] waypoints;
        int waypointIndex;
        float lateralOffset;

        public event Action Leaked;
        public Vector3 StartPosition => GetWaypointPosition(0);

        public void SetPath(Transform[] pathTransforms, float? lateralOffsetRange = null)
        {
            waypoints = pathTransforms;
            waypointIndex = 0;

            var offsetRange = lateralOffsetRange ?? maxLateralOffset;
            lateralOffset = offsetRange > 0f ? UnityEngine.Random.Range(-offsetRange, offsetRange) : 0f;
        }

        public void SetMoveSpeed(float speed)
        {
            moveSpeed = speed;
        }

        void Update()
        {
            if (waypoints == null || waypoints.Length == 0)
            {
                return;
            }

            var targetPosition = GetWaypointPosition(waypointIndex);

            var step = moveSpeed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, step);

            if (Vector3.Distance(transform.position, targetPosition) <= 0.05f)
            {
                waypointIndex++;
                if (waypointIndex >= waypoints.Length)
                {
                    Leaked?.Invoke();
                    Destroy(gameObject);
                }
            }
        }

        Vector3 GetWaypointPosition(int index)
        {
            var waypoint = waypoints[Mathf.Clamp(index, 0, waypoints.Length - 1)];
            if (waypoint == null)
            {
                return transform.position;
            }

            return waypoint.position + GetPerpendicularAt(index) * lateralOffset;
        }

        Vector3 GetPerpendicularAt(int index)
        {
            if (waypoints == null || waypoints.Length == 0)
            {
                return Vector3.right;
            }

            Vector3 forward;
            if (index < waypoints.Length - 1
                && waypoints[index] != null
                && waypoints[index + 1] != null)
            {
                forward = waypoints[index + 1].position - waypoints[index].position;
            }
            else if (index > 0
                && waypoints[index] != null
                && waypoints[index - 1] != null)
            {
                forward = waypoints[index].position - waypoints[index - 1].position;
            }
            else
            {
                return Vector3.right;
            }

            forward.z = 0f;
            if (forward.sqrMagnitude < 0.0001f)
            {
                return Vector3.right;
            }

            forward.Normalize();
            return new Vector3(-forward.y, forward.x, 0f);
        }
    }
}

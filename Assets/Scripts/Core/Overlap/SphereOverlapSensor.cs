using UnityEngine;

namespace Core.Overlap
{
    public class SphereOverlapSensor : BaseOverlapSensor
    {
        [SerializeField]
        private Vector2 offset;
        
        [SerializeField]
        private float radius;
        
        public float Radius => radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);
        
        private void OnDrawGizmosSelected()
        {
            if (!enabled)
            {
                return;
            }
            
            Gizmos.color = Color.green;
            
            const int segments = 36;
            const float step = Mathf.PI * 2f / segments;
            
            Vector3 center = GetCenter();
            
            for (int i = 0; i < segments; i++)
            {

                float prevRadian = step * i;
                float nextRadian = step * (i + 1);
                
                Vector3 startPoint = center + new Vector3(Mathf.Cos(prevRadian), Mathf.Sin(prevRadian), 0) * Radius;
                Vector3 endPoint = center + new Vector3(Mathf.Cos(nextRadian), Mathf.Sin(nextRadian), 0) * Radius;

                Gizmos.DrawLine(startPoint, endPoint);
            }

            if (TryGetComponent(out MovementComponent movement))
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(GetCenter(), GetCenter() + new Vector3(movement.velocity.x, movement.velocity.y, 0) * Time.fixedDeltaTime);
                Gizmos.DrawSphere(GetCenter() + new Vector3(movement.velocity.x, movement.velocity.y, 0) * Time.fixedDeltaTime, Radius);
            }
        }

        public override Vector3 GetCenter()
        {
            Vector3 center = transform.TransformPoint(offset);
            center.z = 0;
            
            return center;
        }

        public override int CheckOverlap(Collider[] result)
        {
            return Physics.OverlapSphereNonAlloc(GetCenter(), Radius, result);
        }

        public override int ShapeCastAll(RaycastHit[] result, Vector3 direction, float maxDistance, int layerMask = -5,
            QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
        {
            return Physics.SphereCastNonAlloc(GetCenter(), Radius, direction, result, maxDistance, layerMask, queryTriggerInteraction);
        }

        public override RaycastHit ShapeCast(Vector3 direction, float maxDistance, int layerMask = -5,
            QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
        {
            RaycastHit result;
            Physics.SphereCast(GetCenter(), Radius, direction, out result, maxDistance, layerMask, queryTriggerInteraction);

            return result;
        }
    }
}
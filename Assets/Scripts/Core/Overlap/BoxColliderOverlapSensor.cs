using UnityEngine;

namespace Core.Overlap
{
    // Box Collider 기반으로 작동하는 Sensor
    [RequireComponent(typeof(BoxCollider))]
    public class BoxColliderOverlapSensor : BaseOverlapSensor
    {
        private BoxCollider boxCollider;

        private Vector3 HalfExtents => Vector3.Scale(boxCollider.size * 0.5f, boxCollider.transform.lossyScale);

        private void Awake()
        {
            boxCollider = GetComponent<BoxCollider>();
        }

        public override Vector3 GetCenter()
        {
            Vector3 center = transform.TransformPoint(boxCollider.center);
            center.z = 0;
            return center;
        }

        public override int CheckOverlap(Collider[] result)
        {
            Quaternion orientation = boxCollider.transform.rotation;
            return Physics.OverlapBoxNonAlloc(GetCenter(), HalfExtents, result, orientation);
        }

        public override int ShapeCastAll(RaycastHit[] result, Vector3 direction, float maxDistance, int layerMask = -5,
            QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
        {
            Quaternion orientation = boxCollider.transform.rotation;
            return Physics.BoxCastNonAlloc(GetCenter(), HalfExtents, direction, result, orientation, maxDistance, layerMask, queryTriggerInteraction);
        }

        public override RaycastHit ShapeCast(Vector3 direction, float maxDistance, int layerMask = -5,
            QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
        {
            RaycastHit result;
            
            Quaternion orientation = boxCollider.transform.rotation;
            Physics.BoxCast(GetCenter(), HalfExtents, direction, out result, orientation, maxDistance, layerMask, queryTriggerInteraction);

            return result;
        }
    }
}
using UnityEngine;

namespace Core.Overlap
{
    // Collider가 있는 지 검사하는 센서
    // 활성화 시 OverlapManager에 등록된다.
    public abstract class BaseOverlapSensor : MonoBehaviour
    {
        private void OnEnable()
        {
            OverlapManager.Instance.Register(this);
        }

        private void OnDisable()
        {
            OverlapManager.Instance?.UnRegister(this);
        }
        
        public abstract Vector3 GetCenter();

        public abstract int CheckOverlap(Collider[] result);
        
        // NonAlloc 만들어주면 좋음.
        public abstract int ShapeCastAll(RaycastHit[] result, Vector3 direction, float maxDistance, int layerMask = -5,
            QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal);
        
        public abstract RaycastHit ShapeCast(Vector3 direction, float maxDistance, int layerMask = -5,
            QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal);

    }
}
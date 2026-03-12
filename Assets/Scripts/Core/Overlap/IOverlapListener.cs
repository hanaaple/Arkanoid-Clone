using UnityEngine;

namespace Core.Overlap
{
    // 충돌체 둘 중 1곳에서 Sensor를 보유해야 감지 가능
    // CCD (연속 충돌 검사)의 경우 MovementComponent와 Sensor를 동시에 보유한 Object만 가능
    
    // 감지 주체(Sensor)는 Collider가 없어도 가능
    // 감지 대상은 Collider가 있어야 감지 가능
    
    // IsTrigger가 false인 경우 OnCollision이 실행
    // OnOverlap은 OnCollision과 중복하여 발생 가능
    public interface IOverlapListener
    {
        public void OnOverlapEnter(GameObject other)
        {
        }

        public void OnOverlapStay(GameObject other)
        {
        }

        public void OnOverlapExit(GameObject other)
        {
        }

        public void OnCollision(GameObject other)
        {
        }
    }
}
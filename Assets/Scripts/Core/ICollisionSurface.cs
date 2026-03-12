using UnityEngine;

namespace Core
{
    public struct ReflectionData
    {
        // 충돌 전 위치
        public Vector2 originPosition;
        // 충돌 후 위치
        public Vector2 resolvedPosition;
        // 반사벡터 (충돌 지점 -> 충돌 후 위치)
        public Vector2 reflectedMovement;
        // 충돌 지점에서의 Shape Center
        public Vector2 hitPointShapeCenter;
    } 

    // 충돌 시 반사 가능한 Interface
    public interface ICollisionSurface
    {
        // 반사벡터가 영 벡터이면 false를 반환 (충돌이 발생하지 않으면)
        bool ResolveCollision(Vector2 origin, Vector2 target, RaycastHit hit, out ReflectionData reflectionData);
    }
}
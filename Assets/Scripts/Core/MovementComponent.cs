using System.Collections.Generic;
using Core.Overlap;
using UnityEngine;

namespace Core
{
    public enum CollisionMode
    {
        Collide,
        PassThrough
    }
    
    // 등속도운동, 회전 X, 충돌 O, 터널링 계산
    
    // collisionMode에 따라 충돌 검사를 진행한다.
    public class MovementComponent : MonoBehaviour
    {
        public Vector2 velocity;
        
        public CollisionMode collisionMode;
        
        
        private readonly RaycastHit[] raycastBuffer = new RaycastHit[BufferMaxCount];
        private readonly Collider[] overlapBuffer = new Collider[BufferMaxCount];
        private readonly HashSet<Collider> currentOverlapColliders = new HashSet<Collider>();

        private const int BufferMaxCount = 16;

        
        private void FixedUpdate()
        {
            Vector2 direction = velocity.normalized;
            float distance = velocity.magnitude * Time.fixedDeltaTime;
            Vector2 targetPosition = new Vector2(transform.position.x, transform.position.y) + direction * distance;

            if (TryGetComponent(out BaseOverlapSensor overlapSensor))
            {
                if (collisionMode == CollisionMode.PassThrough)
                {
                    UpdatePosition(overlapSensor, direction, distance);
                }
                else if(collisionMode == CollisionMode.Collide)
                {
                    Vector2 remainDirection = direction;
                    float remainDistance = distance;
                    Vector2 remainTargetPosition = new Vector2(transform.position.x, transform.position.y) +
                                                   remainDirection * remainDistance;

                    const float skinWidth = 0.001f; // 벽 끼임 방지
                    const int maxIterations = 10; // 무한 루프 방지
                    int iteration = 0;

                    while (remainDistance > Mathf.Epsilon && iteration < maxIterations)
                    {
                        iteration++;

                        RaycastHit raycastHit = overlapSensor.ShapeCast(remainDirection, remainDistance,
                            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                        
                        // 제자리에서 Collision이 발생하면? 낀 상태에서 Collision이
                        if (raycastHit.collider == null)
                        {
                            UpdatePosition(overlapSensor, direction, distance);
                            break;
                        }
                        
                        OverlapManager.Instance.AddPendingCollision(overlapSensor, raycastHit.collider);

                        if (raycastHit.collider.TryGetComponent(out ICollisionSurface surface))
                        {
                            // 반사 결과 예측 후 Update
                            bool isReflectionEnable = surface.ResolveCollision(transform.position, remainTargetPosition, raycastHit, out var reflectionData);
                            
                            UpdatePosition(overlapSensor, remainDirection, (reflectionData.hitPointShapeCenter - reflectionData.originPosition).magnitude);
                            
                            if(isReflectionEnable)
                            {
                                UpdatePosition(overlapSensor, reflectionData.reflectedMovement.normalized,
                                                                reflectionData.reflectedMovement.magnitude);
                                
                                remainDistance = reflectionData.reflectedMovement.magnitude;
                                remainDirection = reflectionData.reflectedMovement.normalized;
                                remainTargetPosition = reflectionData.resolvedPosition;
    
                                velocity = reflectionData.reflectedMovement.normalized * velocity.magnitude;
                            }
                            else
                            {
                                remainDistance = 0;
                                // 이전 충돌 혹은 충돌 전의 이동 방향으로 velocity
                                velocity = remainDirection * velocity.magnitude;
                            }
                        }
                        else
                        {
                            // 반사없이 충돌 위치에서 막힘.
                            float safeDistance = Mathf.Max(raycastHit.distance - skinWidth, 0f);
                            UpdatePosition(overlapSensor, direction, safeDistance);

                            velocity = direction * velocity.magnitude;
                            break;
                        }
                    }
                }
            }
            else
            {
                // 단순 Movement
                transform.position = targetPosition;
            }
        }

        // Pass PassThrough 이동 Update
        // 이동 경로에 Sweep(Shape Cast)를 통해 터널링 개선 및 Overlap Event Dispatch
        private void UpdatePosition(BaseOverlapSensor overlapSensor, Vector3 direction, float distance)
        {
            currentOverlapColliders.Clear();
            
            Vector3 targetPosition = transform.position + direction * distance;
            
            // 이동 경로 Cast
            int hitCount = overlapSensor.ShapeCastAll(raycastBuffer, direction, distance);

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hitResult = raycastBuffer[i];

                OverlapManager.Instance.AddPendingOverlapEnter(overlapSensor, hitResult.collider);
            }
            
            // 이동
            transform.position = targetPosition;
            
            // 멈춘 위치 Overlap Check
            int overlapCount = overlapSensor.CheckOverlap(overlapBuffer);

            for (int i = 0; i < overlapCount; i++)
            {
                Collider hitResult = overlapBuffer[i];
                
                currentOverlapColliders.Add(hitResult);
            }

            // 멈춘 위치에 없는 이전에 검출된 Overlap에 대해 Exit
            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hitResult = raycastBuffer[i];

                if (!currentOverlapColliders.Contains(hitResult.collider))
                {
                    OverlapManager.Instance.AddPendingOverlapExit(overlapSensor, hitResult.collider);
                }
            }
        }
    }
}
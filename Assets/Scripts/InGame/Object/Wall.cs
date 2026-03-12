using Core;
using UnityEngine;

namespace InGame.Object
{
    [RequireComponent(typeof(BoxCollider))]
    public class Wall : MonoBehaviour, ICollisionSurface
    {
        public bool ResolveCollision(Vector2 origin, Vector2 target, RaycastHit hit, out ReflectionData reflectionData)
        {
            const float skin = 0.001f;
            
            reflectionData = new ReflectionData();
            
            Vector2 moveVec = target - origin;
            Vector2 direction = (target - origin).normalized;

            float safeDistance = Mathf.Max(0, hit.distance - skin);
            Vector2 safeHitPoint = origin + safeDistance * direction;
            
            float remainDistance = moveVec.magnitude - safeDistance;
            Vector2 remainMovement = direction * remainDistance;

            Vector2 reflectedMovement = Vector2.Reflect(remainMovement, hit.normal);

            reflectionData.originPosition = origin;
            reflectionData.reflectedMovement = reflectedMovement;
            reflectionData.resolvedPosition = safeHitPoint + reflectedMovement;
            reflectionData.hitPointShapeCenter = safeHitPoint;

            if (reflectedMovement.magnitude > Mathf.Epsilon)
            {
                return true;
            }

            return false;
        }
    }
}
using Core;
using Core.Overlap;
using InGame.Interface;
using UnityEngine;

namespace InGame.Object
{
    // 투사체 이미지가 2개여도 1개로 작동함.
    [RequireComponent(typeof(MovementComponent), typeof(BoxCollider), typeof(BoxColliderOverlapSensor))]
    public class Laser : MonoBehaviour, IOverlapListener, IOutOfBoundsDespawnable
    {
        private void OnDisable()
        {
            ObjectPool.Return(gameObject);
        }

        public void OnOverlapEnter(GameObject other)
        {
            // 굳이 Ball처럼 Interface로 나누기에는 작아서 if로 직접함.
            if (other.TryGetComponent(out Brick brick))
            {
                brick.OnHit();
                Despawn();
            }
            else if (other.TryGetComponent(out Wall wall))
            {
                Despawn();
            }
        }
        
        public void Despawn()
        {
            gameObject.SetActive(false);
        }

        public void Fire(Vector2 spawnPoint, Vector2 velocity)
        {
            transform.position = spawnPoint;
            MovementComponent movementComponent = GetComponent<MovementComponent>();
            movementComponent.velocity = velocity;
        }
    }
}
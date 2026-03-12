using Core;
using Core.Overlap;
using InGame.Interface;
using InGame.Manager;
using UnityEngine;

namespace InGame.Object
{
    [RequireComponent(typeof(MovementComponent), typeof(SphereOverlapSensor))]
    public class EnergyBall : MonoBehaviour, IOverlapListener, IInGameContextUser, IOutOfBoundsDespawnable 
    {
        private MovementComponent movementComponent;
        private BaseOverlapSensor overlapSensor;

        private InGameContext inGameContext;

        private void Awake()
        {
            movementComponent = GetComponent<MovementComponent>();
            overlapSensor = GetComponent<SphereOverlapSensor>();
        }

        private void OnEnable()
        {
            inGameContext.RegisterBall(this);
            SetActiveBall(true);
        }

        private void OnDisable()
        {
            SetActiveBall(false);
            inGameContext.UnRegisterBall(this);
            ObjectPool.Return(gameObject);
            inGameContext = null;
        }

        public void Bind(InGameContext context)
        {
            inGameContext = context;
        }

        public void Despawn()
        {
            gameObject.SetActive(false);
        }

        public void SetSpeed(float speed)
        {
            movementComponent.velocity = movementComponent.velocity.normalized * speed;
        }

        public void Fire(Vector2 direction)
        {
            SetActiveBall(true);
            movementComponent.velocity = direction.normalized * inGameContext.BallSpeed;
        }

        // Default State is Active
        public void SetActiveBall(bool isActive)
        {
            if (isActive)
            {
                overlapSensor.enabled = true;
                movementComponent.enabled = true;
            }
            else
            {
                overlapSensor.enabled = false;
                movementComponent.enabled = false;
            }
        }
    }
}
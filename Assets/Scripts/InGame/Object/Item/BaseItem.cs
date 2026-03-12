using Core;
using Core.Overlap;
using InGame.Interface;
using InGame.Manager;
using UnityEngine;

namespace InGame.Object.Item
{
    // Item Base Class
    [RequireComponent(typeof(BoxCollider), typeof(BoxColliderOverlapSensor), typeof(MovementComponent))]
    public abstract class BaseItem : MonoBehaviour, IOverlapListener, IInGameContextUser, IOutOfBoundsDespawnable
    {
        [SerializeField] private float speed = 3f;
        
        protected InGameContext inGameContext;

        public void Start()
        {
            MovementComponent movementComponent = GetComponent<MovementComponent>();
            movementComponent.velocity = Vector2.down * speed;
        }
        
        private void OnEnable()
        {
            inGameContext.RegisterItem(this);
        }

        private void OnDisable()
        {
            inGameContext.UnRegisterItem(this);
            ObjectPool.Return(gameObject);
            inGameContext = null;
        }

        public void Bind(InGameContext context)
        {
            inGameContext = context;
        }

        public void OnOverlapEnter(GameObject other)
        {
            if (other.TryGetComponent<Baus>(out var baus))
            {
                inGameContext.PickItem(this);

                Despawn();
            }
        }
        
        public void Despawn()
        {
            gameObject.SetActive(false);
        }

        public abstract void ApplyItem(StageManager stageManager);
    }
}
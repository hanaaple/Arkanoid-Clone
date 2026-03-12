using Core;
using InGame.Object;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InGame
{
    // Baus의 Input, Control을 담당하는 클래스
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float bausSpeed;

        [SerializeField] private Bounds movementBounds;

        [SerializeField] private InputActionReference fireActionReference;
        [SerializeField] private InputActionReference moveActionReference;

        private MovementComponent bausMovementComponent;
        
        private Baus baus;
        
        private float bausWidth;

        private bool isFireEnable;

        public void Bind(Baus baus)
        {
            this.baus = baus;
            bausWidth = baus.GetComponent<BoxCollider>().size.x;
            bausMovementComponent = baus.GetComponent<MovementComponent>();
        }

        private void OnEnable()
        {
            moveActionReference.action.Enable();
            fireActionReference.action.Enable();

            fireActionReference.action.performed += OnFire;
        }
        
        private void OnDisable()
        {
            fireActionReference.action.performed -= OnFire;

            moveActionReference.action.Disable();
            fireActionReference.action.Disable();
        }

        private void FixedUpdate()
        {
            Move();
        }

        public void Fire()
        {
            if (isFireEnable)
            {
                baus.OnFire();
            }
        }
        
        public void SetInputEnable(bool enable)
        {
            if (enable)
            {
                moveActionReference.action.Enable();
                fireActionReference.action.Enable();
            }
            else
            {
                moveActionReference.action.Disable();
                fireActionReference.action.Disable();
            }
        }
        
        public void SetFireEnable(bool enable)
        {
            isFireEnable = enable;
        }

        private void OnFire(InputAction.CallbackContext context)
        {
            Fire();
        }

        private void Move()
        {
            if (!moveActionReference.action.enabled)
            {
                bausMovementComponent.velocity = Vector2.zero;
                return;
            }
            
            Vector2 moveInput = moveActionReference.action.ReadValue<Vector2>();
            Vector2 targetVelocity = Vector2.zero;
            
            if (moveInput.x > 0)
            {
                float remainDistance = Mathf.Abs((movementBounds.max.x - bausWidth * 0.5f) - bausMovementComponent.transform.position.x);
                float maximumSpeed = bausSpeed;

                if (bausSpeed * Time.fixedDeltaTime > remainDistance)
                {
                    maximumSpeed = remainDistance;
                }
                
                targetVelocity = new Vector2(maximumSpeed, 0);
            }
            else if (moveInput.x < 0)
            {
                float remainDistance = Mathf.Abs(bausMovementComponent.transform.position.x - (movementBounds.min.x + bausWidth * 0.5f));
                float maximumSpeed = bausSpeed;

                if (bausSpeed * Time.fixedDeltaTime > remainDistance)
                {
                    maximumSpeed = remainDistance;
                }
                
                targetVelocity = new Vector2(-maximumSpeed, 0);    
            }
            
            bausMovementComponent.velocity = targetVelocity;
        }
        
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;

            Gizmos.DrawWireCube(
                movementBounds.center,
                movementBounds.size
            ); 
        }

        public void SetPosition(Vector2 position)
        {
            baus.transform.position = position;
        }
    }
}
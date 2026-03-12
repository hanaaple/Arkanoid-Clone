using System.Collections;
using Core;
using Core.Overlap;
using InGame.Interface;
using InGame.Manager;
using UnityEngine;

namespace InGame.Object
{
    public enum BausMode
    {
        Default = 0,
        Laser = 1,
        Catch = 2,
        Expand = 3
    }

    // 플레이어가 조종하는 패들
    [RequireComponent(typeof(BoxCollider), typeof(MovementComponent))]
    public class Baus : MonoBehaviour, ICollisionSurface, IOverlapListener, IInGameContextUser
    {
        [SerializeField] private GameObject laserPrefab;
        [SerializeField] private float laserSpeed = 5;
        
        private BoxCollider boxCollider;
        private Animator animator;
        private MovementComponent movementComponent;
        
        private InGameContext inGameContext;
        
        
        private EnergyBall attachedEnergyBall;

        private BausMode mode;

        private const float MaxBounceAngle = 30f;
        
        private readonly int reviveHash = Animator.StringToHash("Revive");
        private readonly int modeHash = Animator.StringToHash("Mode");
        private readonly int deathHash = Animator.StringToHash("Death");
        private float attachPointRatio;

        private void Awake()
        {
            boxCollider = GetComponent<BoxCollider>();
            animator = GetComponent<Animator>();
            movementComponent = GetComponent<MovementComponent>();
        }

        public void Bind(InGameContext context)
        {
            inGameContext = context;
        }

        private void Update()
        {
            if (attachedEnergyBall != null)
            {
                Vector3 halfExtents = Vector3.Scale(boxCollider.size * 0.5f, boxCollider.transform.lossyScale);
                SphereOverlapSensor sphereOverlapSensor = attachedEnergyBall.GetComponent<SphereOverlapSensor>();
                attachedEnergyBall.transform.position = transform.TransformPoint(boxCollider.center) + new Vector3((halfExtents.x - sphereOverlapSensor.Radius * 0.5f) * attachPointRatio, halfExtents.y + 0.1f, 0);
            }
        }

        public void OnCollision(GameObject other)
        {
            if (mode == BausMode.Catch && other.TryGetComponent(out EnergyBall energyBall))
            {
                SphereOverlapSensor sphereOverlapSensor = energyBall.GetComponent<SphereOverlapSensor>();
                
                Vector3 relativeWorldPos = transform.InverseTransformPoint(energyBall.transform.position);
                relativeWorldPos = Vector3.Scale(relativeWorldPos, transform.lossyScale);
                Vector3 halfExtents = Vector3.Scale(boxCollider.size * 0.5f, boxCollider.transform.lossyScale);
                float attachableHalfWidth = halfExtents.x - sphereOverlapSensor.Radius * 0.5f;
                float attachPointRatio = Mathf.Clamp(relativeWorldPos.x / attachableHalfWidth, -1f, 1f);
                
                AttachEnergyBall(energyBall, attachPointRatio);
            }
        }

        public void OnFire()
        {
            if (attachedEnergyBall != null)
            {
                TryShootAttachedEnergyBall();
            }
            
            if (mode == BausMode.Laser)
            {
                GameObject itemGameObject = InGameSpawner.Spawn(laserPrefab);
                Laser laser = itemGameObject.GetComponent<Laser>();
                
                laser.Fire(transform.TransformPoint(boxCollider.center), laserSpeed * Vector2.up);
            }
        }
        
        public void Revive()
        {
            animator.SetTrigger(reviveHash);
        }

        public void Death()
        {
            animator.SetTrigger(deathHash);
            inGameContext.ChangeBausMode(BausMode.Default);
        }
        
        // do not use this function directly (have to call by stageManager)
        public void ChangeMode(BausMode bausMode)
        {
            BausMode prevMode = mode;
            mode = bausMode;
            animator.SetInteger(modeHash, (int)bausMode);

            if (prevMode == BausMode.Catch)
            {
                TryShootAttachedEnergyBall();
            }
        }
        
        /// <param name="attachPointRatio">Attach Point -1 ~ 1</param>
        public void AttachEnergyBall(EnergyBall energyBall, float attachPointRatio)
        {
            attachedEnergyBall = energyBall;
            this.attachPointRatio = attachPointRatio;

            energyBall.SetActiveBall(false);
        }
        
        public void SetActiveBaus(bool isActive)
        {
            if (isActive)
            {
                boxCollider.enabled = true;
                movementComponent.enabled = true;
            }
            else
            {
                boxCollider.enabled = false;
                movementComponent.enabled = false;
            }
        }
        
        public bool ResolveCollision(Vector2 origin, Vector2 target, RaycastHit hit, out ReflectionData reflectionData)
        {
            const float skin = 0.001f;
            
            reflectionData = new ReflectionData();
            
            Vector2 reflectedDir = GetBallShootDirection(hit.point);

            float movementDistance = (target - origin).magnitude;
            Vector2 direction = (target - origin).normalized;
            
            float safeHitDistance = Mathf.Max(0, hit.distance - skin);
            Vector2 safeHitPoint = origin + safeHitDistance * direction;
            
            float resolvedSpeed = movementDistance - safeHitDistance;
    
            reflectionData.originPosition = origin;
            reflectionData.hitPointShapeCenter = safeHitPoint;
            reflectionData.reflectedMovement = reflectedDir * resolvedSpeed;
            reflectionData.resolvedPosition = reflectionData.hitPointShapeCenter + reflectionData.reflectedMovement;

            if (reflectionData.reflectedMovement.magnitude > Mathf.Epsilon)
            {
                return true;
            }
            
            return false;
        }

        // Animation Event
        public void ReviveAttachedEnergyBall(float timer)
        {
            if (attachedEnergyBall != null)
            {
                StartCoroutine(FadeInEnergyBall(attachedEnergyBall, timer));
            }
        }
        
        private IEnumerator FadeInEnergyBall(EnergyBall energyBall, float fadeTime)
        {
            SpriteRenderer[] spriteRenderers = energyBall.GetComponentsInChildren<SpriteRenderer>();
            float timer = 0;
            while (fadeTime > timer)
            {
                foreach (var spriteRenderer in spriteRenderers)
                {
                    Color color = spriteRenderer.color;
                    color.a = timer / fadeTime;
                    spriteRenderer.color = color;
                }

                timer += Time.deltaTime;
                yield return null;
            }

            foreach (var spriteRenderer in spriteRenderers)
            {
                Color color = spriteRenderer.color;
                color.a = 1;
                spriteRenderer.color = color;
            }
        }

        private void TryShootAttachedEnergyBall()
        {
            if (attachedEnergyBall == null)
            {
                return;
            }
            
            attachedEnergyBall.SetActiveBall(true);
            
            Vector2 shootDirection = GetBallShootDirection(attachedEnergyBall.transform.position);
            
            attachedEnergyBall.Fire(shootDirection);

            attachedEnergyBall = null;
        }

        private Vector2 GetBallShootDirection(Vector2 hitPoint)
        {
            float paddleWidth = boxCollider.bounds.size.x;
            float paddleCenterX = boxCollider.bounds.center.x;

            // -1 ~ 1
            float relativeHitPoint = (hitPoint.x - paddleCenterX) / (paddleWidth * 0.5f);
            relativeHitPoint = Mathf.Clamp(relativeHitPoint, -1f, 1f);
            
            float bounceAngle = relativeHitPoint * MaxBounceAngle;
            Quaternion rotation = Quaternion.Euler(0, 0, -bounceAngle);
            Vector2 reflectedDir = rotation * Vector2.up;

            return reflectedDir;
        }
    }
}
using Core;
using Core.Overlap;
using InGame.Interface;
using InGame.Manager;
using InGame.Object.Item;
using UnityEngine;

namespace InGame.Object
{
    // 벽돌 or 블록
    [RequireComponent(typeof(BoxCollider))]
    public class Brick : MonoBehaviour, ICollisionSurface, IOverlapListener, IInGameContextUser
    {
        [SerializeField] private int hp;
        [SerializeField] private int score;

        [Range(0f, 1f)]
        [SerializeField] private float itemProbability;
        
        [SerializeField] private GameObject[] randomItemPrefabs;

        protected InGameContext inGameContext;

        private void OnEnable()
        {
            inGameContext.AddBrickCount(1);
        }

        private void OnDisable()
        {
            inGameContext.AddBrickCount(-1);
        }

        public void Bind(InGameContext context)
        {
            inGameContext = context;
        }
        
        protected virtual int GetScore()
        {
            return score;
        }

        public void OnCollision(GameObject other)
        {
            if (other.TryGetComponent(out EnergyBall energyBall))
            {
                OnHit();
            }
        }

        public void OnHit()
        {
            hp--;

            if (inGameContext.VisibleBallCount == 1 && inGameContext.SpawnedItemCount == 0)
            {
                float probability = Random.Range(0f, 1f);
                if (probability > itemProbability)
                {
                    int randomItemIndex = Random.Range(0, randomItemPrefabs.Length);
                    GameObject randomItemPrefab = randomItemPrefabs[randomItemIndex];

                    GameObject itemGameObject = InGameSpawner.Spawn(randomItemPrefab, inGameContext);
                    BaseItem item = itemGameObject.GetComponent<BaseItem>();

                    item.transform.position = transform.position;
                }
            }

            if (hp <= 0)
            {
                inGameContext.AddScore(GetScore());
                Destroy(gameObject);
            }
        }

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
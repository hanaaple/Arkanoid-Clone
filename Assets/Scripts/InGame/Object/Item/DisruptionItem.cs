using Core;
using InGame.Manager;
using UnityEngine;

namespace InGame.Object.Item
{
    public class DisruptionItem : BaseItem
    {
        [SerializeField] private GameObject energyBallPrefab;

        public override void ApplyItem(StageManager stageManager)
        {
            inGameContext.ChangeBausMode(BausMode.Default);

            EnergyBall activeEnergyBall = stageManager.GetActiveEnergyBall();
            
            Vector3 posOffset = new Vector3(0.05f, 0, 0);

            Vector2 originalDir = activeEnergyBall.GetComponent<MovementComponent>().velocity.normalized;
            float splitAngle = 20f;
            
            Vector2 dir1 = Rotate(originalDir, +splitAngle);
            Vector2 dir2 = Rotate(originalDir, -splitAngle);

            SpawnAndFireBall(activeEnergyBall.transform.position + posOffset, dir1);
            SpawnAndFireBall(activeEnergyBall.transform.position - posOffset, dir2);
        }

        private void SpawnAndFireBall(Vector2 position, Vector2 direction)
        {
            GameObject inGameObject = InGameSpawner.Spawn(energyBallPrefab, inGameContext);

            EnergyBall energyBall = inGameObject.GetComponent<EnergyBall>();
            
            energyBall.transform.position = position;

            energyBall.Fire(direction);
        }

        private static Vector2 Rotate(Vector2 v, float angleDegrees)
        {
            float rad = angleDegrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);

            float x = v.x * cos - v.y * sin;
            float y = v.x * sin + v.y * cos;

            return new Vector2(x, y);
        }
    }
}
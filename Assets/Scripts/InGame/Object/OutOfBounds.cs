using Core.Overlap;
using InGame.Interface;
using UnityEngine;

namespace InGame.Object
{
    // 투사체가 범위를 벗아난 경우 Despawn하는 클래스
    [RequireComponent(typeof(BoxCollider))]
    public class OutOfBounds : MonoBehaviour, IOverlapListener
    {
        public void OnOverlapEnter(GameObject other)
        {
            if (other.TryGetComponent(out IOutOfBoundsDespawnable target))
            {
                target.Despawn();
            }
        }
    }
}
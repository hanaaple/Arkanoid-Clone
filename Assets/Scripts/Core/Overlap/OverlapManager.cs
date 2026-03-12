using System.Collections.Generic;
using UnityEngine;

namespace Core.Overlap
{
    // Overlap (충돌 제외) 검사 Manager
    // Sensor에 의해 탐지된 Collider를 대상으로 검사한다.
    // Sensor가 자동으로 CollisionManager에 등록된다.
    
    // 모든 Script보다 후순위 Script Execution Order를 보유함.
    public class OverlapManager : MonoBehaviour
    {
        private class OverlapState
        {
            public HashSet<Collider> Current = new(16);
            public HashSet<Collider> Prev    = new(16);
        }

        private static OverlapManager instance;

        public static OverlapManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<OverlapManager>();
                    if (instance)
                    {
                        DontDestroyOnLoad(instance.gameObject);
                    }
                }
                return instance;
            }
        }

        private HashSet<BaseOverlapSensor> overlapSensors = new HashSet<BaseOverlapSensor>();

        private readonly Dictionary<BaseOverlapSensor, OverlapState> overlapStates = new Dictionary<BaseOverlapSensor, OverlapState>();
        
        private readonly Dictionary<BaseOverlapSensor, HashSet<Collider>> pendingOverlapEnter = new Dictionary<BaseOverlapSensor, HashSet<Collider>>();
        private readonly Dictionary<BaseOverlapSensor, HashSet<Collider>> pendingOverlapExit = new Dictionary<BaseOverlapSensor, HashSet<Collider>>();
        
        private readonly Dictionary<BaseOverlapSensor, HashSet<Collider>> pendingCollisionEnter = new Dictionary<BaseOverlapSensor, HashSet<Collider>>();

        private readonly HashSet<BaseOverlapSensor> pendingAdd = new HashSet<BaseOverlapSensor>();
        private readonly HashSet<BaseOverlapSensor> pendingRemove = new HashSet<BaseOverlapSensor>();
        
        private Collider[] overlapResultBuffer = new Collider[OverlapBufferMaxCount];

        private const int OverlapBufferMaxCount = 16;
        
        
        private void FixedUpdate()
        {
            // Pending Check
            foreach (var sensor in overlapSensors)
            {
                var state = overlapStates[sensor];

                state.Current.Clear();
            }
            
            foreach (var overlapSensor in pendingAdd)
            {
                RegisterInternal(overlapSensor);
            }
            
            foreach (var overlapSensor in pendingRemove)
            {
                UnRegisterInternal(overlapSensor);
            }
            
            pendingAdd.Clear();
            pendingRemove.Clear();
            
            foreach (var (sensor, others) in pendingOverlapEnter)
            {
                // pendingOverlapEnter로 들어온 sensor는 이미 Register 됨.
                
                var prevSet = overlapStates[sensor].Prev;
                var currentSet = overlapStates[sensor].Current;

                foreach (Collider other in others)
                {
                    if (sensor.gameObject == other.gameObject)
                    {
                        continue;
                    }

                    if (!prevSet.Contains(other) && currentSet.Add(other))
                    {
                        TryDispatchOverlapEnter(sensor, other);
                    }
                }
            }

            foreach (var (sensor, others) in pendingOverlapExit)
            {
                if (overlapStates.TryGetValue(sensor, out OverlapState state))
                {
                    var prevSet = state.Prev;
                    var currentSet = state.Current;

                    foreach (Collider other in others)
                    {
                        if (currentSet.Remove(other) || prevSet.Contains(other))
                        {
                            TryDispatchOverlapExit(sensor, other);
                        }
                    }
                }
            }
            
            foreach (var (sensor, others) in pendingCollisionEnter)
            {
                foreach (var other in others)
                {
                    TryDispatchCollisionEnter(sensor, other);
                }
            }

            pendingOverlapEnter.Clear();
            pendingOverlapExit.Clear();
            pendingCollisionEnter.Clear();
            
            // 등록된 Sensor overlap 검사
            foreach (var sensor in overlapSensors)
            {
                var prevSet = overlapStates[sensor].Prev;
                var currentSet = overlapStates[sensor].Current;

                int hitCount = sensor.CheckOverlap(overlapResultBuffer);

                for (int i = 0; i < hitCount; i++)
                {
                    Collider hitResult = overlapResultBuffer[i];
                    if (hitResult.gameObject == sensor.gameObject)
                    {
                        continue;
                    }

                    if (currentSet.Add(hitResult))
                    {
                        if (!prevSet.Contains(hitResult))
                        {
                            TryDispatchOverlapEnter(hitResult, sensor);
                        }
                        else
                        {
                            TryDispatchOverlapStay(hitResult, sensor);
                        }
                    }
                }

                foreach (Collider prev in prevSet)
                {
                    if (prev == null)
                    {
                        continue;
                    }
                    
                    if (!currentSet.Contains(prev))
                    {
                        TryDispatchOverlapExit(prev, sensor);
                    }
                }
            }

            foreach (var sensor in overlapSensors)
            {
                var state = overlapStates[sensor];

                (state.Current, state.Prev) = (state.Prev, state.Current);
            }
        }

        public void AddPendingCollision(BaseOverlapSensor sensor, Collider other)
        {
            if (!pendingCollisionEnter.TryGetValue(sensor, out var targets))
            {
                targets = new HashSet<Collider>();
                pendingCollisionEnter.Add(sensor, targets);
            }
            
            pendingCollisionEnter[sensor].Add(other);
        }

        public void AddPendingOverlapEnter(BaseOverlapSensor sensor, Collider other)
        {
            if (!pendingOverlapEnter.TryGetValue(sensor, out var targets))
            {
                targets = new HashSet<Collider>();
                pendingOverlapEnter.Add(sensor, targets);
            }
            
            pendingOverlapEnter[sensor].Add(other);

            Register(sensor);
        }
        
        public void AddPendingOverlapExit(BaseOverlapSensor sensor, Collider other)
        {
            if (!pendingOverlapExit.TryGetValue(sensor, out var targets))
            {
                targets = new HashSet<Collider>();
                pendingOverlapExit.Add(sensor, targets);
            }
            
            pendingOverlapExit[sensor].Add(other);
        }
        
        public void Register(BaseOverlapSensor overlapSensor)
        {
            pendingAdd.Add(overlapSensor);
        }

        public void UnRegister(BaseOverlapSensor overlapSensor)
        {
            pendingRemove.Add(overlapSensor);
        }

        private void RegisterInternal(BaseOverlapSensor overlapSensor)
        {
            overlapSensors.Add(overlapSensor);
            if (!overlapStates.ContainsKey(overlapSensor))
            {
                overlapStates.Add(overlapSensor, new OverlapState());
            }
        }

        private void UnRegisterInternal(BaseOverlapSensor overlapSensor)
        {
            overlapSensors.Remove(overlapSensor);
            overlapStates.Remove(overlapSensor);
            pendingOverlapEnter.Remove(overlapSensor);
            pendingOverlapExit.Remove(overlapSensor);
            pendingCollisionEnter.Remove(overlapSensor);
        }
        
        private void TryDispatchOverlapEnter(Component a, Component b)
        {
            IOverlapListener aOverlapListener = a.GetComponent<IOverlapListener>();
            IOverlapListener bOverlapListener = b.GetComponent<IOverlapListener>();

            aOverlapListener?.OnOverlapEnter(b.gameObject);
            bOverlapListener?.OnOverlapEnter(a.gameObject);
        }
        
        private void TryDispatchOverlapStay(Component a, Component b)
        {
            IOverlapListener aOverlapListener = a.GetComponent<IOverlapListener>();
            IOverlapListener bOverlapListener = b.GetComponent<IOverlapListener>();

            aOverlapListener?.OnOverlapStay(b.gameObject);
            bOverlapListener?.OnOverlapStay(a.gameObject);
        }
        
        private void TryDispatchOverlapExit(Component a, Component b)
        {
            IOverlapListener aOverlapListener = a.GetComponent<IOverlapListener>();
            IOverlapListener bOverlapListener = b.GetComponent<IOverlapListener>();
            
            aOverlapListener?.OnOverlapExit(b.gameObject);
            bOverlapListener?.OnOverlapExit(a.gameObject);
        }
        
        private void TryDispatchCollisionEnter(Component a, Component b)
        {
            IOverlapListener aOverlapListener = a.GetComponent<IOverlapListener>();
            IOverlapListener bOverlapListener = b.GetComponent<IOverlapListener>();
            
            aOverlapListener?.OnCollision(b.gameObject);
            bOverlapListener?.OnCollision(a.gameObject);
        }
    }
}
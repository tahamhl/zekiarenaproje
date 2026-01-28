using UnityEngine;
using System.Collections.Generic;

namespace ZekiArena.Agents
{
    /// <summary>
    /// Agent'ın çevresini algılama sistemi
    /// Raycast ve sensor kullanarak çevredeki objeleri tespit eder
    /// </summary>
    public class AgentPerception : MonoBehaviour
    {
        [Header("Sensor Ayarları")]
        public float sensorRange = 15f;      // Sensör menzili (artırıldı)
        public int numberOfRays = 12;        // Kaç yöne raycast atılacak (8'den 12'ye)
        public LayerMask detectionMask;      // Tespit edilecek objeler
        
        [Header("Tespit Edilen Objeler")]
        public GameObject nearestResource;   // En yakın kaynak
        public GameObject nearestWall;       // En yakın duvar
        public GameObject nearestAgent;      // En yakın ajan
        
        private float[] sensorDistances;     // Her yöndeki mesafe bilgisi
        
        void Awake()
        {
            InitializeSensors();
        }
        
        void Start()
        {
            InitializeSensors();
        }
        
        void InitializeSensors()
        {
            if (sensorDistances == null || sensorDistances.Length != numberOfRays)
            {
                sensorDistances = new float[numberOfRays];
            }
        }
        
        void Update()
        {
            PerformSensorScan();
        }
        
        /// <summary>
        /// Çevrede sensor taraması yap
        /// </summary>
        void PerformSensorScan()
        {
            // Sensörler başlatılmamışsa başlat
            InitializeSensors();
            
            float angleStep = 360f / numberOfRays;
            nearestResource = null;
            nearestWall = null;
            nearestAgent = null;
            
            float closestResourceDist = Mathf.Infinity;
            float closestWallDist = Mathf.Infinity;
            float closestAgentDist = Mathf.Infinity;
            
            for (int i = 0; i < numberOfRays; i++)
            {
                float angle = angleStep * i;
                Vector3 direction = Quaternion.Euler(0, angle, 0) * transform.forward;
                
                RaycastHit hit;
                if (Physics.Raycast(transform.position, direction, out hit, sensorRange, detectionMask))
                {
                    sensorDistances[i] = hit.distance;
                    
                    // Kaynak tespiti
                    if (hit.collider.CompareTag("Resource"))
                    {
                        if (hit.distance < closestResourceDist)
                        {
                            closestResourceDist = hit.distance;
                            nearestResource = hit.collider.gameObject;
                        }
                    }
                    // Duvar tespiti
                    else if (hit.collider.CompareTag("Wall"))
                    {
                        if (hit.distance < closestWallDist)
                        {
                            closestWallDist = hit.distance;
                            nearestWall = hit.collider.gameObject;
                        }
                    }
                    // Diğer ajan tespiti
                    else if (hit.collider.CompareTag("Agent") && hit.collider.gameObject != gameObject)
                    {
                        if (hit.distance < closestAgentDist)
                        {
                            closestAgentDist = hit.distance;
                            nearestAgent = hit.collider.gameObject;
                        }
                    }
                }
                else
                {
                    sensorDistances[i] = sensorRange;
                }
            }
        }
        
        /// <summary>
        /// Sensor verilerini normalize edilmiş array olarak al
        /// </summary>
        public float[] GetNormalizedSensorData()
        {
            // Sensörler henüz başlatılmamışsa başlat
            InitializeSensors();
            
            float[] normalized = new float[numberOfRays];
            for (int i = 0; i < numberOfRays; i++)
            {
                if (sensorDistances != null && i < sensorDistances.Length)
                {
                    normalized[i] = sensorDistances[i] / sensorRange;
                }
                else
                {
                    normalized[i] = 1f; // Varsayılan: uzakta
                }
            }
            return normalized;
        }
        
        /// <summary>
        /// Debug için sensörleri görselleştir
        /// </summary>
        void OnDrawGizmosSelected()
        {
            if (!Application.isPlaying) return;
            
            float angleStep = 360f / numberOfRays;
            
            for (int i = 0; i < numberOfRays; i++)
            {
                float angle = angleStep * i;
                Vector3 direction = Quaternion.Euler(0, angle, 0) * transform.forward;
                
                Gizmos.color = Color.yellow;
                Gizmos.DrawRay(transform.position, direction * sensorRange);
            }
            
            // En yakın kaynak
            if (nearestResource != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(transform.position, nearestResource.transform.position);
            }
            
            // En yakın duvar
            if (nearestWall != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, nearestWall.transform.position);
            }
        }
    }
}


using UnityEngine;
using System.Collections.Generic;
using ZekiArena.AI;
using ZekiArena.Managers;

namespace ZekiArena.Agents
{
    /// <summary>
    /// Ana Agent kontrolcüsü
    /// Tüm AI sistemlerini birleştirir ve agent'ın davranışını yönetir
    /// </summary>
    [RequireComponent(typeof(AgentPerception))]
    [RequireComponent(typeof(QLearning))]
    public class AgentController : MonoBehaviour
    {
        [Header("Agent Özellikleri")]
        public AgentGenes genes;
        public int agentID;
        public Color agentColor;
        
        [Header("Durum Bilgileri")]
        public float health = 100f;
        public int resourcesCollected = 0;
        public float survivalTime = 0f;
        public bool isAlive = true;
        
        [Header("Hareket")]
        public float currentSpeed = 3f;
        public float rotationSpeed = 180f;
        
        private AgentPerception perception;
        private QLearning qLearning;
        private Rigidbody rb;
        private MeshRenderer meshRenderer;
        
        // Pathfinding
        private Vector3 targetPosition;
        private bool hasTarget = false;
        private bool episodeRunning = true; // Episode çalışıyor mu?
        
        void Start()
        {
            perception = GetComponent<AgentPerception>();
            qLearning = GetComponent<QLearning>();
            rb = GetComponent<Rigidbody>();
            meshRenderer = GetComponentInChildren<MeshRenderer>();
            
            // Genleri uygula
            ApplyGenes();
            
            // Renk ayarla
            if (meshRenderer != null)
            {
                meshRenderer.material.color = agentColor;
            }
        }
        
        void Update()
        {
            if (!isAlive) return;
            
            // Episode bitti mi kontrol et
            if (GameManager.Instance != null)
            {
                var stats = GameManager.Instance.GetStats();
                // Episode running değilse hareket etme
                if (stats.ContainsKey("Episode") && !episodeRunning)
                {
                    return;
                }
            }
            
            survivalTime += Time.deltaTime;
            
            // Q-Learning ile karar ver
            MakeDecision();
        }
        
        void FixedUpdate()
        {
            if (!isAlive || !episodeRunning) return;
            
            // Duvara çok yakınsa KAÇIN!
            if (perception.nearestWall != null)
            {
                float wallDist = Vector3.Distance(transform.position, perception.nearestWall.transform.position);
                
                if (wallDist < 3f) // 2'den 3'e artırıldı (daha erken tepki)
                {
                    // Duvardan kaç!
                    Vector3 escapeDirection = (transform.position - perception.nearestWall.transform.position).normalized;
                    escapeDirection.y = 0;
                    
                    // Duvara çok yakınsa (1.5 birim)
                    if (wallDist < 1.5f)
                    {
                        // ACİL GERİ ÇEKİL!
                        rb.velocity = escapeDirection * currentSpeed * 1.5f; // Hızlı kaç
                        hasTarget = false;
                        
                        // Yönünü de çevir
                        if (escapeDirection != Vector3.zero)
                        {
                            transform.rotation = Quaternion.LookRotation(escapeDirection);
                        }
                        return;
                    }
                    else
                    {
                        // Yavaşla ve sap
                        currentSpeed *= 0.5f;
                        
                        // Hedefe giderken duvarı dolaş
                        if (hasTarget)
                        {
                            Vector3 toTarget = (targetPosition - transform.position).normalized;
                            Vector3 blended = (toTarget + escapeDirection * 2f).normalized; // Duvardan kaçınmaya öncelik ver
                            targetPosition = transform.position + blended * 5f;
                        }
                    }
                }
            }
            
            // Hedefe doğru hareket et
            if (hasTarget)
            {
                MoveTowardsTarget();
            }
            else
            {
                // Hedef yoksa yavaşla
                rb.velocity = Vector3.Lerp(rb.velocity, Vector3.zero, Time.fixedDeltaTime * 2f);
            }
        }
        
        /// <summary>
        /// Genetik özellikleri uygula
        /// </summary>
        public void ApplyGenes()
        {
            if (genes != null)
            {
                currentSpeed = genes.speed;
                
                // Perception component'i yoksa al
                if (perception == null)
                    perception = GetComponent<AgentPerception>();
                
                // Perception varsa sensor range'i ayarla
                if (perception != null)
                    perception.sensorRange = genes.sensorRange;
            }
        }
        
        /// <summary>
        /// Q-Learning ile karar ver
        /// </summary>
        void MakeDecision()
        {
            if (perception == null || qLearning == null) return;
            
            // Mevcut durumu al
            float[] sensorData = perception.GetNormalizedSensorData();
            string currentState = qLearning.GetStateString(sensorData, resourcesCollected > 0);
            
            // Aksiyon seç
            QLearning.Action action = qLearning.ChooseAction(currentState);
            
            // Aksiyonu uygula
            ExecuteAction(action);
            
            // Ödül hesapla
            float reward = CalculateReward();
            
            // Q-değerlerini güncelle
            string newState = qLearning.GetStateString(perception.GetNormalizedSensorData(), resourcesCollected > 0);
            qLearning.UpdateQValue(newState, reward);
        }
        
        /// <summary>
        /// Seçilen aksiyonu uygula
        /// </summary>
        void ExecuteAction(QLearning.Action action)
        {
            // ÖNCELİK 1: Duvara çok yakınsa ÖNCE KAÇ!
            if (perception.nearestWall != null)
            {
                float wallDist = Vector3.Distance(transform.position, perception.nearestWall.transform.position);
                if (wallDist < 2.5f) // Öncelik: duvardan kaç
                {
                    Vector3 escapeDir = (transform.position - perception.nearestWall.transform.position).normalized;
                    targetPosition = transform.position + escapeDir * 8f;
                    hasTarget = true;
                    return; // Diğer aksiyonları atla
                }
            }
            
            // ÖNCELİK 2: En yakın kaynak varsa ve yol temizse ona git!
            if (perception.nearestResource != null)
            {
                Vector3 toResource = perception.nearestResource.transform.position - transform.position;
                
                // Kaynağa giderken arada duvar var mı kontrol et
                RaycastHit hit;
                if (!Physics.Raycast(transform.position + Vector3.up * 0.5f, toResource.normalized, out hit, toResource.magnitude) ||
                    !hit.collider.CompareTag("Wall"))
                {
                    // Yol temiz, kaynağa git
                    targetPosition = perception.nearestResource.transform.position;
                    hasTarget = true;
                    return;
                }
                // Yol temiz değilse, duvarı dolaş (aşağıdaki kodlar çalışsın)
            }
            
            // Kaynak yoksa aksiyon uygula
            switch (action)
            {
                case QLearning.Action.MoveForward:
                    targetPosition = transform.position + transform.forward * 5f;
                    hasTarget = true;
                    break;
                    
                case QLearning.Action.MoveBackward:
                    targetPosition = transform.position - transform.forward * 3f;
                    hasTarget = true;
                    break;
                    
                case QLearning.Action.TurnLeft:
                    transform.Rotate(0, -90f * Time.deltaTime, 0);
                    break;
                    
                case QLearning.Action.TurnRight:
                    transform.Rotate(0, 90f * Time.deltaTime, 0);
                    break;
                    
                case QLearning.Action.CollectResource:
                    // Kaynak ara
                    GameObject[] resources = GameObject.FindGameObjectsWithTag("Resource");
                    if (resources.Length > 0)
                    {
                        // En yakın kaynağı bul
                        GameObject closest = null;
                        float minDist = Mathf.Infinity;
                        foreach (var res in resources)
                        {
                            float dist = Vector3.Distance(transform.position, res.transform.position);
                            if (dist < minDist)
                            {
                                minDist = dist;
                                closest = res;
                            }
                        }
                        if (closest != null)
                        {
                            targetPosition = closest.transform.position;
                            hasTarget = true;
                        }
                    }
                    break;
                    
                case QLearning.Action.Idle:
                    // İdle yerine rastgele hareket
                    targetPosition = transform.position + new Vector3(Random.Range(-5f, 5f), 0, Random.Range(-5f, 5f));
                    hasTarget = true;
                    break;
            }
            
            // Duvardan kaçın
            if (perception.nearestWall != null)
            {
                float wallDist = Vector3.Distance(transform.position, perception.nearestWall.transform.position);
                if (wallDist < 3f)
                {
                    // Duvardan uzaklaş
                    Vector3 awayFromWall = transform.position - perception.nearestWall.transform.position;
                    targetPosition = transform.position + awayFromWall.normalized * 5f;
                    hasTarget = true;
                }
            }
        }
        
        /// <summary>
        /// Hedefe doğru hareket et
        /// </summary>
        void MoveTowardsTarget()
        {
            Vector3 direction = (targetPosition - transform.position).normalized;
            direction.y = 0;
            
            // Çoklu raycast - önü, sağ, sol kontrol et
            bool wallAhead = false;
            float checkDistance = 4f; // Kontrol mesafesi artırıldı
            
            // ÖN kontrol
            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up * 0.5f, direction, out hit, checkDistance))
            {
                if (hit.collider.CompareTag("Wall"))
                {
                    wallAhead = true;
                    
                    if (hit.distance < 2f) // Çok yakın!
                    {
                        // ACİL DURUM: Tam dur ve yön değiştir
                        hasTarget = false;
                        rb.velocity = Vector3.zero;
                        
                        // Duvara göre sağ veya sol seç
                        Vector3 wallNormal = hit.normal;
                        Vector3 slideDir = Vector3.Cross(wallNormal, Vector3.up);
                        
                        // En uzak yönü seç
                        Vector3 rightCheck = transform.position + slideDir * 3f;
                        Vector3 leftCheck = transform.position - slideDir * 3f;
                        
                        // Sağ tarafı kontrol et
                        bool rightClear = !Physics.Raycast(transform.position, slideDir, 3f);
                        bool leftClear = !Physics.Raycast(transform.position, -slideDir, 3f);
                        
                        if (rightClear)
                            targetPosition = rightCheck;
                        else if (leftClear)
                            targetPosition = leftCheck;
                        else
                            targetPosition = transform.position - transform.forward * 5f; // Geri git
                        
                        return;
                    }
                    
                    // Yavaşla ve sap
                    currentSpeed = genes != null ? genes.speed * 0.4f : 2f;
                    
                    // Duvar normaline göre kaydır
                    Vector3 reflectNormal = hit.normal; // wallNormal yerine reflectNormal
                    direction = Vector3.Reflect(direction, reflectNormal).normalized;
                }
            }
            
            // Eğer yol açıksa normal hız
            if (!wallAhead)
            {
                currentSpeed = genes != null ? genes.speed : 5f;
            }
            
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 6f);
            }
            
            // Hareket et
            Vector3 newVelocity = transform.forward * currentSpeed;
            newVelocity.y = rb.velocity.y; // Gravity koru
            rb.velocity = newVelocity;
            
            // Hedefe yaklaştık mı?
            float distance = Vector3.Distance(transform.position, targetPosition);
            if (distance < 1.5f)
            {
                hasTarget = false;
            }
        }
        
        /// <summary>
        /// Ödül hesapla
        /// </summary>
        float CalculateReward()
        {
            float reward = 0f;
            
            // Hayatta kalmak için küçük ödül
            reward += 0.01f;
            
            // Duvardan uzak kalmak için ÖDÜL!
            if (perception.nearestWall != null)
            {
                float wallDistance = Vector3.Distance(transform.position, perception.nearestWall.transform.position);
                
                if (wallDistance > 5f)
                {
                    // Duvardan uzaksa ÖDÜL (+)
                    reward += 0.5f;
                }
                else if (wallDistance > 3f)
                {
                    // Orta mesafe, nötr
                    reward += 0.1f;
                }
                else if (wallDistance > 2f)
                {
                    // Yakın, küçük ceza
                    reward -= 1f;
                }
                else
                {
                    // ÇOK YAKIN, BÜYÜK CEZA!
                    reward -= 5f; // 2'den 5'e artırıldı
                }
            }
            
            // Kaynağa yaklaşmak ödül
            if (perception.nearestResource != null)
            {
                float resourceDist = Vector3.Distance(transform.position, perception.nearestResource.transform.position);
                if (resourceDist < 8f)
                {
                    reward += (8f - resourceDist) * 0.3f; // Yaklaştıkça daha fazla ödül
                }
            }
            
            // Health düşükse ceza
            if (health < 50f)
            {
                reward -= 1f;
            }
            
            return reward;
        }
        
        /// <summary>
        /// Kaynak topla
        /// </summary>
        public void CollectResource()
        {
            resourcesCollected++;
            health = Mathf.Min(health + 10f, 100f);
            
            // GameManager'a bildir
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnResourceCollected();
            }
            
            // ÇOK BÜYÜK ÖDÜL ver
            float reward = 50f;
            string state = qLearning.GetStateString(perception.GetNormalizedSensorData(), true);
            qLearning.UpdateQValue(state, reward);
            
            Debug.Log($"🟢 Agent {agentID} kaynak topladı! Toplam: {resourcesCollected}");
        }
        
        /// <summary>
        /// Hasar al
        /// </summary>
        public void TakeDamage(float damage)
        {
            health -= damage;
            
            // Ceza ver
            float reward = -5f;
            string state = qLearning.GetStateString(perception.GetNormalizedSensorData(), resourcesCollected > 0);
            qLearning.UpdateQValue(state, reward);
            
            if (health <= 0)
            {
                Die();
            }
        }
        
        /// <summary>
        /// Agent öldü
        /// </summary>
        void Die()
        {
            isAlive = false;
            
            // Fitness hesapla
            if (genes != null)
            {
                genes.fitness = CalculateFitness();
            }
            
            // Görünümü değiştir
            if (meshRenderer != null)
            {
                meshRenderer.material.color = Color.gray;
            }
            
            // Fizik durur
            rb.velocity = Vector3.zero;
            rb.isKinematic = true;
        }
        
        /// <summary>
        /// Fitness hesapla (Genetic Algorithm için)
        /// </summary>
        float CalculateFitness()
        {
            float fitness = 0f;
            
            // Hayatta kalma süresi
            fitness += survivalTime * 2f;
            
            // Toplanan kaynaklar
            fitness += resourcesCollected * 50f;
            
            // Q-Learning başarısı
            fitness += qLearning.GetTotalReward() * 0.5f;
            
            return fitness;
        }
        
        /// <summary>
        /// Agent'ı resetle (yeni nesil için)
        /// </summary>
        public void ResetAgent(Vector3 startPosition)
        {
            transform.position = startPosition;
            transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
            
            health = 100f;
            resourcesCollected = 0;
            survivalTime = 0f;
            isAlive = true;
            hasTarget = false;
            episodeRunning = true; // Episode yeniden başladı
            
            rb.isKinematic = false;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            
            qLearning.ResetReward();
            
            ApplyGenes();
            
            if (meshRenderer != null)
            {
                meshRenderer.material.color = agentColor;
            }
        }
        
        /// <summary>
        /// Episode'u durdur (GameManager'dan çağrılır)
        /// </summary>
        public void StopEpisode()
        {
            episodeRunning = false;
            if (rb != null)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
        
        void OnCollisionEnter(Collision collision)
        {
            // Duvara çarpma - BÜYÜK CEZA!
            if (collision.gameObject.CompareTag("Wall"))
            {
                TakeDamage(10f);
                
                // Çok büyük negatif ödül
                float penalty = -15f; // -10'dan -15'e artırıldı
                string state = qLearning.GetStateString(perception.GetNormalizedSensorData(), resourcesCollected > 0);
                qLearning.UpdateQValue(state, penalty);
                
                // GÜÇLÜ geri sek
                Vector3 bounceDirection = transform.position - collision.contacts[0].point;
                bounceDirection.y = 0;
                
                if (bounceDirection != Vector3.zero)
                {
                    // Velocity'yi sıfırla önce
                    rb.velocity = Vector3.zero;
                    
                    // Sonra güçlü geri it
                    rb.AddForce(bounceDirection.normalized * 8f, ForceMode.Impulse); // 5'ten 8'e
                    
                    // Yönünü de değiştir
                    transform.rotation = Quaternion.LookRotation(bounceDirection);
                    
                    // Yeni hedef belirle (duvarın tersi yönde)
                    targetPosition = transform.position + bounceDirection.normalized * 10f;
                    hasTarget = true;
                }
            }
        }
        
        void OnCollisionStay(Collision collision)
        {
            // Duvarda TAKILI KALMA!
            if (collision.gameObject.CompareTag("Wall"))
            {
                // Acil geri çekil
                Vector3 escapeDir = transform.position - collision.contacts[0].point;
                escapeDir.y = 0;
                
                if (escapeDir != Vector3.zero)
                {
                    rb.velocity = escapeDir.normalized * currentSpeed * 2f; // Hızlı kaç
                    hasTarget = false;
                }
            }
        }
        
        void OnTriggerEnter(Collider other)
        {
            // Kaynak toplama (trigger ile)
            if (other.gameObject.CompareTag("Resource"))
            {
                CollectResource();
                Destroy(other.gameObject);
            }
        }
    }
}


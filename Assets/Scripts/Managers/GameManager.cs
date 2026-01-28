using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using ZekiArena.AI;
using ZekiArena.Agents;

namespace ZekiArena.Managers
{
    /// <summary>
    /// Ana oyun yöneticisi
    /// Agent'ları spawn eder, episode'ları yönetir, evrim işlemlerini yapar
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        
        [Header("Prefablar")]
        public GameObject agentPrefab;
        public GameObject resourcePrefab;
        public GameObject wallPrefab;
        
        [Header("Arena Ayarları")]
        public Vector2 arenaSize = new Vector2(50, 50);
        public int initialResourceCount = 15; // 20'den 15'e (daha hızlı bitiş)
        public int wallCount = 8; // 10'dan 8'e (daha az engel)
        
        [Header("Episode Ayarları")]
        public float episodeDuration = 30f; // Bir episode süresi (60'tan 30'a düşürüldü)
        public int agentCount = 10; // Agent sayısı (20'den 10'a düşürüldü)
        
        [Header("Spawn Pozisyonları")]
        public Transform arenaCenter;
        
        private List<AgentController> agents = new List<AgentController>();
        private List<GameObject> resources = new List<GameObject>();
        private GeneticAlgorithm geneticAlgorithm;
        
        private float episodeTimer = 0f;
        private int currentEpisode = 0;
        private bool episodeRunning = false;
        
        // İstatistikler
        public int totalResourcesCollected = 0;
        public float bestFitnessEver = 0f;
        
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        void Start()
        {
            geneticAlgorithm = GetComponent<GeneticAlgorithm>();
            
            if (geneticAlgorithm == null)
            {
                geneticAlgorithm = gameObject.AddComponent<GeneticAlgorithm>();
            }
            
            // GeneticAlgorithm ayarlarını yap ve population'ı oluştur
            geneticAlgorithm.populationSize = agentCount;
            geneticAlgorithm.InitializePopulation();
            
            // Arena'yı hazırla
            SetupArena();
            
            // İlk episode'u başlat
            StartNewEpisode();
        }
        
        void Update()
        {
            if (!episodeRunning) return;
            
            episodeTimer += Time.deltaTime;
            
            // Episode bitti mi? (Süre doldu)
            if (episodeTimer >= episodeDuration)
            {
                EndEpisode();
                return;
            }
            
            // Tüm kaynaklar toplandı mı?
            GameObject[] remainingResourcesArray = GameObject.FindGameObjectsWithTag("Resource");
            int remainingResources = remainingResourcesArray != null ? remainingResourcesArray.Length : 0;
            
            if (remainingResources == 0 && totalResourcesCollected > 0)
            {
                Debug.Log($"🎊 TÜM KAYNAKLAR TOPLANDI! ({totalResourcesCollected}/{initialResourceCount}) Episode bitiyor...");
                EndEpisode();
                return;
            }
            
            // Tüm agent'lar öldü mü?
            if (agents.Count > 0 && agents.All(a => !a.isAlive))
            {
                Debug.Log("TÜM AJANLAR ÖLDÜ! Episode bitiyor...");
                EndEpisode();
                return;
            }
        }
        
        /// <summary>
        /// Arena'yı hazırla - duvarlar ve engeller oluştur
        /// </summary>
        void SetupArena()
        {
            // Ground'a collider ekle
            GameObject ground = GameObject.Find("Ground");
            if (ground != null && ground.GetComponent<Collider>() == null)
            {
                ground.AddComponent<MeshCollider>();
            }
            
            float halfX = arenaSize.x / 2;
            float halfY = arenaSize.y / 2;
            
            // Arena duvarları oluştur (daha yüksek)
            CreateWall(new Vector3(0, 1f, halfY), new Vector3(arenaSize.x, 2, 1)); // Kuzey
            CreateWall(new Vector3(0, 1f, -halfY), new Vector3(arenaSize.x, 2, 1)); // Güney
            CreateWall(new Vector3(halfX, 1f, 0), new Vector3(1, 2, arenaSize.y)); // Doğu
            CreateWall(new Vector3(-halfX, 1f, 0), new Vector3(1, 2, arenaSize.y)); // Batı
            
            // Rastgele iç engeller (daha yüksek)
            for (int i = 0; i < wallCount; i++)
            {
                Vector3 randomPos = GetRandomPositionInArena();
                randomPos.y = 1f; // Yükseklik ayarla
                Vector3 randomSize = new Vector3(Random.Range(2f, 5f), 2f, Random.Range(2f, 5f));
                CreateWall(randomPos, randomSize);
            }
        }
        
        /// <summary>
        /// Duvar oluştur
        /// </summary>
        void CreateWall(Vector3 position, Vector3 scale)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.position = position;
            wall.transform.localScale = scale;
            wall.tag = "Wall";
            wall.layer = LayerMask.NameToLayer("Default");
            
            // Materyal
            Renderer renderer = wall.GetComponent<Renderer>();
            renderer.material.color = new Color(0.3f, 0.3f, 0.3f);
        }
        
        /// <summary>
        /// Yeni episode başlat
        /// </summary>
        void StartNewEpisode()
        {
            currentEpisode++;
            episodeTimer = 0f;
            episodeRunning = true;
            totalResourcesCollected = 0;
            
            Debug.Log($"Episode {currentEpisode} başladı - Nesil {geneticAlgorithm.currentGeneration}");
            
            // Agent'ları spawn et veya resetle
            if (agents.Count == 0)
            {
                SpawnInitialAgents();
            }
            else
            {
                ResetAgents();
            }
            
            // Kaynakları spawn et
            SpawnResources();
        }
        
        /// <summary>
        /// Episode bitir
        /// </summary>
        void EndEpisode()
        {
            episodeRunning = false;
            
            // TÜM AJANLARI DURDUR!
            foreach (var agent in agents)
            {
                if (agent != null)
                {
                    agent.StopEpisode(); // Episode'u durdur
                    Rigidbody rb = agent.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        rb.velocity = Vector3.zero;
                        rb.angularVelocity = Vector3.zero;
                    }
                }
            }
            
            // Kalan kaynak kontrolü
            GameObject[] remainingResourcesArray = GameObject.FindGameObjectsWithTag("Resource");
            int remainingResources = remainingResourcesArray != null ? remainingResourcesArray.Length : 0;
            
            if (remainingResources == 0 && totalResourcesCollected > 0)
            {
                Debug.Log($"🎊🎊🎊 TÜM KAYNAKLAR TOPLANDI! Episode {currentEpisode} bitti! {totalResourcesCollected}/{initialResourceCount} kaynak - Süre: {episodeTimer:F1}s 🎊🎊🎊");
            }
            else
            {
                Debug.Log($"🏁 Episode {currentEpisode} bitti! Toplanan: {totalResourcesCollected}/{initialResourceCount} kaynak, Kalan: {remainingResources}, Süre: {episodeTimer:F1}s");
            }
            
            // En iyi fitness'ı güncelle
            if (agents.Count > 0)
            {
                float currentBest = agents.Max(a => a.genes != null ? a.genes.fitness : 0f);
                if (currentBest > bestFitnessEver)
                {
                    bestFitnessEver = currentBest;
                    Debug.Log($"🏆 YENİ REKOR FITNESS: {bestFitnessEver:F0}");
                }
            }
            
            // Evrim işlemi - yeni nesil oluştur
            EvolvePopulation();
            
            // Yeni episode'a geç (1 saniye bekle)
            Invoke("StartNewEpisode", 1f);
        }
        
        /// <summary>
        /// İlk agent'ları spawn et
        /// </summary>
        void SpawnInitialAgents()
        {
            List<AgentGenes> population = geneticAlgorithm.GetPopulation();
            
            // Population'ın yeterli büyüklükte olduğundan emin ol
            if (population == null || population.Count < agentCount)
            {
                Debug.LogError("Population yeterli büyüklükte değil!");
                return;
            }
            
            for (int i = 0; i < agentCount; i++)
            {
                Vector3 spawnPos = GetRandomPositionInArena();
                GameObject agentObj = Instantiate(agentPrefab, spawnPos, Quaternion.identity);
                
                // Rigidbody ayarları
                Rigidbody rb = agentObj.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
                }
                
                // Collider kontrolü
                if (agentObj.GetComponent<Collider>() == null)
                {
                    CapsuleCollider col = agentObj.AddComponent<CapsuleCollider>();
                    col.radius = 0.5f;
                    col.height = 2f;
                }
                
                AgentController agent = agentObj.GetComponent<AgentController>();
                if (agent != null && i < population.Count)
                {
                    agent.agentID = i;
                    agent.genes = population[i];
                    agent.agentColor = Color.HSVToRGB((float)i / agentCount, 0.8f, 0.9f);
                    agent.ApplyGenes();
                    
                    agents.Add(agent);
                }
            }
        }
        
        /// <summary>
        /// Agent'ları resetle
        /// </summary>
        void ResetAgents()
        {
            for (int i = 0; i < agents.Count; i++)
            {
                Vector3 spawnPos = GetRandomPositionInArena();
                agents[i].ResetAgent(spawnPos);
            }
        }
        
        /// <summary>
        /// Populasyonu evolve et
        /// </summary>
        void EvolvePopulation()
        {
            // Mevcut agent'ların genlerini topla
            List<AgentGenes> currentGenes = agents.Select(a => a.genes).ToList();
            
            // Her agent için fitness'ı hesapla
            foreach (var agent in agents)
            {
                if (agent.genes != null)
                {
                    agent.genes.fitness = agent.resourcesCollected * 50f + agent.survivalTime * 2f;
                }
            }
            
            // Yeni nesil oluştur
            List<AgentGenes> newGeneration = geneticAlgorithm.EvolvePopulation(currentGenes);
            
            // Yeni genleri agent'lara ata
            for (int i = 0; i < agents.Count && i < newGeneration.Count; i++)
            {
                agents[i].genes = newGeneration[i];
            }
            
            Debug.Log($"Nesil {geneticAlgorithm.currentGeneration} - En İyi Fitness: {geneticAlgorithm.bestFitness:F2}, Ortalama: {geneticAlgorithm.averageFitness:F2}");
        }
        
        /// <summary>
        /// Kaynakları spawn et
        /// </summary>
        void SpawnResources()
        {
            // Eski kaynakları temizle
            foreach (var resource in resources)
            {
                if (resource != null)
                    Destroy(resource);
            }
            resources.Clear();
            
            // Yeni kaynaklar oluştur
            for (int i = 0; i < initialResourceCount; i++)
            {
                Vector3 spawnPos = GetRandomPositionInArena();
                spawnPos.y = 1.5f; // Ground'un üstünde
                
                GameObject resource = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                resource.transform.position = spawnPos;
                resource.transform.localScale = Vector3.one * 0.8f;
                resource.tag = "Resource";
                
                // Collider'ı trigger yap (toplanabilir olsun)
                SphereCollider collider = resource.GetComponent<SphereCollider>();
                if (collider != null)
                {
                    collider.isTrigger = true;
                }
                
                // Materyal
                Renderer renderer = resource.GetComponent<Renderer>();
                renderer.material.color = Color.green;
                
                resources.Add(resource);
            }
        }
        
        /// <summary>
        /// Arena içinde rastgele pozisyon al
        /// </summary>
        Vector3 GetRandomPositionInArena()
        {
            float x = Random.Range(-arenaSize.x / 2 + 5, arenaSize.x / 2 - 5);
            float z = Random.Range(-arenaSize.y / 2 + 5, arenaSize.y / 2 - 5);
            // Y pozisyonunu 2 yap (Ground'un üstünde)
            return new Vector3(x, 2f, z);
        }
        
        /// <summary>
        /// Kaynak toplandığında çağrılır
        /// </summary>
        public void OnResourceCollected()
        {
            totalResourcesCollected++;
        }
        
        /// <summary>
        /// İstatistikleri al (UI için)
        /// </summary>
        public Dictionary<string, object> GetStats()
        {
            Dictionary<string, object> stats = new Dictionary<string, object>();
            
            // Kalan kaynak sayısını hesapla
            GameObject[] remainingResourcesArray = GameObject.FindGameObjectsWithTag("Resource");
            int remainingResources = remainingResourcesArray != null ? remainingResourcesArray.Length : 0;
            
            stats["Episode"] = currentEpisode;
            stats["Generation"] = geneticAlgorithm.currentGeneration;
            stats["Time"] = episodeTimer;
            stats["AliveAgents"] = agents.Count(a => a.isAlive);
            stats["TotalAgents"] = agents.Count;
            stats["ResourcesCollected"] = totalResourcesCollected;
            stats["RemainingResources"] = remainingResources; // Kalan kaynak
            stats["BestFitness"] = geneticAlgorithm.bestFitness;
            stats["AvgFitness"] = geneticAlgorithm.averageFitness;
            stats["BestFitnessEver"] = bestFitnessEver;
            
            return stats;
        }
    }
}


using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace ZekiArena.AI
{
    /// <summary>
    /// Agent'ın genetik özellikleri (DNA)
    /// </summary>
    [System.Serializable]
    public class AgentGenes
    {
        public float speed;              // Hareket hızı
        public float sensorRange;        // Algılama menzili
        public float aggression;         // Saldırganlık seviyesi
        public float resourcePriority;   // Kaynak toplama önceliği
        public float survivalInstinct;   // Hayatta kalma içgüdüsü
        
        public float fitness = 0f;       // Bu genlerin başarı skoru
        
        /// <summary>
        /// Rastgele genler oluştur
        /// </summary>
        public static AgentGenes CreateRandom()
        {
            AgentGenes genes = new AgentGenes();
            genes.speed = Random.Range(4f, 8f); // Daha hızlı
            genes.sensorRange = Random.Range(8f, 20f); // Daha geniş algılama
            genes.aggression = Random.Range(0f, 1f);
            genes.resourcePriority = Random.Range(0.5f, 1f); // Daha yüksek kaynak önceliği
            genes.survivalInstinct = Random.Range(0f, 1f);
            return genes;
        }
        
        /// <summary>
        /// İki genin çaprazlanması (Crossover)
        /// </summary>
        public static AgentGenes Crossover(AgentGenes parent1, AgentGenes parent2)
        {
            AgentGenes child = new AgentGenes();
            
            // Her özelliği rastgele bir ebeveynden al
            child.speed = Random.value > 0.5f ? parent1.speed : parent2.speed;
            child.sensorRange = Random.value > 0.5f ? parent1.sensorRange : parent2.sensorRange;
            child.aggression = Random.value > 0.5f ? parent1.aggression : parent2.aggression;
            child.resourcePriority = Random.value > 0.5f ? parent1.resourcePriority : parent2.resourcePriority;
            child.survivalInstinct = Random.value > 0.5f ? parent1.survivalInstinct : parent2.survivalInstinct;
            
            return child;
        }
        
        /// <summary>
        /// Mutasyon uygula
        /// </summary>
        public void Mutate(float mutationRate, float mutationAmount)
        {
            if (Random.value < mutationRate)
                speed += Random.Range(-mutationAmount, mutationAmount);
            
            if (Random.value < mutationRate)
                sensorRange += Random.Range(-mutationAmount * 2, mutationAmount * 2);
            
            if (Random.value < mutationRate)
                aggression = Mathf.Clamp01(aggression + Random.Range(-mutationAmount, mutationAmount));
            
            if (Random.value < mutationRate)
                resourcePriority = Mathf.Clamp01(resourcePriority + Random.Range(-mutationAmount, mutationAmount));
            
            if (Random.value < mutationRate)
                survivalInstinct = Mathf.Clamp01(survivalInstinct + Random.Range(-mutationAmount, mutationAmount));
            
            // Limitleri kontrol et
            speed = Mathf.Clamp(speed, 4f, 8f);
            sensorRange = Mathf.Clamp(sensorRange, 8f, 20f);
        }
        
        /// <summary>
        /// Genlerin kopyasını oluştur
        /// </summary>
        public AgentGenes Clone()
        {
            AgentGenes clone = new AgentGenes();
            clone.speed = this.speed;
            clone.sensorRange = this.sensorRange;
            clone.aggression = this.aggression;
            clone.resourcePriority = this.resourcePriority;
            clone.survivalInstinct = this.survivalInstinct;
            clone.fitness = this.fitness;
            return clone;
        }
    }
    
    /// <summary>
    /// Genetik Algoritma Yöneticisi
    /// Populasyonu yönetir, evrim işlemlerini yapar
    /// </summary>
    public class GeneticAlgorithm : MonoBehaviour
    {
        [Header("Genetik Algoritma Parametreleri")]
        public int populationSize = 10; // 20'den 10'a düşürüldü
        public float mutationRate = 0.15f; // 0.1'den 0.15'e (daha fazla mutasyon)
        public float mutationAmount = 0.5f;
        public int eliteCount = 2; // En iyiler direkt geçirilir
        
        [Header("Nesil Bilgileri")]
        public int currentGeneration = 0;
        public float bestFitness = 0f;
        public float averageFitness = 0f;
        
        private List<AgentGenes> population = new List<AgentGenes>();
        private List<AgentGenes> nextGeneration = new List<AgentGenes>();
        
        void Start()
        {
            // Population yoksa oluştur
            if (population.Count == 0)
            {
                InitializePopulation();
            }
        }
        
        /// <summary>
        /// İlk populasyonu oluştur
        /// </summary>
        public void InitializePopulation()
        {
            population.Clear();
            for (int i = 0; i < populationSize; i++)
            {
                population.Add(AgentGenes.CreateRandom());
            }
        }
        
        /// <summary>
        /// Yeni nesil oluştur (evrim)
        /// </summary>
        public List<AgentGenes> EvolvePopulation(List<AgentGenes> currentPop)
        {
            // Fitness'a göre sırala
            currentPop = currentPop.OrderByDescending(g => g.fitness).ToList();
            
            // İstatistikleri güncelle
            bestFitness = currentPop[0].fitness;
            averageFitness = currentPop.Average(g => g.fitness);
            currentGeneration++;
            
            nextGeneration.Clear();
            
            // Elitleri direkt kopyala (en başarılılar)
            for (int i = 0; i < eliteCount && i < currentPop.Count; i++)
            {
                nextGeneration.Add(currentPop[i].Clone());
            }
            
            // Geri kalanlar için çaprazlama ve mutasyon
            while (nextGeneration.Count < populationSize)
            {
                AgentGenes parent1 = SelectParent(currentPop);
                AgentGenes parent2 = SelectParent(currentPop);
                
                AgentGenes child = AgentGenes.Crossover(parent1, parent2);
                child.Mutate(mutationRate, mutationAmount);
                
                nextGeneration.Add(child);
            }
            
            return nextGeneration;
        }
        
        /// <summary>
        /// Ebeveyn seçimi (Roulette Wheel Selection)
        /// Fitness'i yüksek olanların seçilme şansı daha yüksek
        /// </summary>
        AgentGenes SelectParent(List<AgentGenes> pop)
        {
            float totalFitness = pop.Sum(g => Mathf.Max(0, g.fitness));
            
            if (totalFitness <= 0)
            {
                return pop[Random.Range(0, pop.Count)];
            }
            
            float randomValue = Random.Range(0f, totalFitness);
            float runningSum = 0f;
            
            foreach (AgentGenes genes in pop)
            {
                runningSum += Mathf.Max(0, genes.fitness);
                if (runningSum >= randomValue)
                {
                    return genes;
                }
            }
            
            return pop[pop.Count - 1];
        }
        
        /// <summary>
        /// Mevcut populasyonu al
        /// </summary>
        public List<AgentGenes> GetPopulation()
        {
            return population;
        }
        
        /// <summary>
        /// Populasyonu güncelle
        /// </summary>
        public void SetPopulation(List<AgentGenes> newPop)
        {
            population = newPop;
        }
    }
}


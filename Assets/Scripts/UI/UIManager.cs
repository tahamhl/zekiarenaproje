using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshPro için eklendi
using System.Collections.Generic;
using ZekiArena.Managers;

namespace ZekiArena.UI
{
    /// <summary>
    /// UI Yöneticisi
    /// Ekranda istatistikleri, grafikleri ve bilgileri gösterir
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("UI Elementleri")]
        public TMP_Text episodeText;
        public TMP_Text generationText;
        public TMP_Text timeText;
        public TMP_Text agentsText;
        public TMP_Text resourcesText;
        public TMP_Text fitnessText;
        public TMP_Text bestFitnessEverText;
        
        [Header("Grafik")]
        public RectTransform graphContainer;
        public GameObject graphPointPrefab;
        
        private List<float> fitnessHistory = new List<float>();
        private List<GameObject> graphPoints = new List<GameObject>();
        
        void Update()
        {
            UpdateUI();
        }
        
        /// <summary>
        /// UI'ı güncelle
        /// </summary>
        void UpdateUI()
        {
            if (GameManager.Instance == null) return;
            
            Dictionary<string, object> stats = GameManager.Instance.GetStats();
            
            if (episodeText != null)
            {
                episodeText.text = $"Episode: {stats["Episode"]}";
                episodeText.fontSize = 18;
            }
            
            if (generationText != null)
            {
                generationText.text = $"Nesil: {stats["Generation"]}";
                generationText.fontSize = 18;
            }
            
            if (timeText != null)
            {
                float time = (float)stats["Time"];
                timeText.text = $"Sure: {time:F1}s";
                timeText.fontSize = 16;
            }
            
            if (agentsText != null)
            {
                agentsText.text = $"Ajanlar: {stats["AliveAgents"]}/{stats["TotalAgents"]}";
                agentsText.fontSize = 16;
            }
            
            if (resourcesText != null)
            {
                int collected = (int)stats["ResourcesCollected"];
                int remaining = (int)stats["RemainingResources"];
                resourcesText.text = $"Kaynak: {collected} / Kalan: {remaining}";
                resourcesText.fontSize = 16;
            }
            
            if (fitnessText != null)
            {
                float bestFit = (float)stats["BestFitness"];
                float avgFit = (float)stats["AvgFitness"];
                fitnessText.text = $"Fitness: {bestFit:F0} / Ort: {avgFit:F0}";
                fitnessText.fontSize = 16;
            }
            
            if (bestFitnessEverText != null)
            {
                float bestEver = (float)stats["BestFitnessEver"];
                bestFitnessEverText.text = $"Rekor: {bestEver:F0}";
                bestFitnessEverText.fontSize = 16;
            }
        }
        
        /// <summary>
        /// Fitness grafiğini güncelle
        /// </summary>
        public void UpdateFitnessGraph(float newFitness)
        {
            if (graphContainer == null) return;
            
            fitnessHistory.Add(newFitness);
            
            // Grafik noktası ekle
            if (graphPointPrefab != null)
            {
                GameObject point = Instantiate(graphPointPrefab, graphContainer);
                graphPoints.Add(point);
                
                // Pozisyonu ayarla
                RectTransform rectTransform = point.GetComponent<RectTransform>();
                float xPos = (fitnessHistory.Count - 1) * 10f;
                float yPos = newFitness * 2f; // Ölçekleme
                rectTransform.anchoredPosition = new Vector2(xPos, yPos);
            }
            
            // Maksimum nokta sayısı
            if (fitnessHistory.Count > 100)
            {
                fitnessHistory.RemoveAt(0);
                if (graphPoints.Count > 0)
                {
                    Destroy(graphPoints[0]);
                    graphPoints.RemoveAt(0);
                }
            }
        }
        
        /// <summary>
        /// Grafiği temizle
        /// </summary>
        public void ClearGraph()
        {
            fitnessHistory.Clear();
            
            foreach (var point in graphPoints)
            {
                if (point != null)
                    Destroy(point);
            }
            graphPoints.Clear();
        }
    }
}


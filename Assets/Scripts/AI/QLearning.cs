using UnityEngine;
using System.Collections.Generic;

namespace ZekiArena.AI
{
    /// <summary>
    /// Q-Learning Reinforcement Learning implementasyonu
    /// Agent'lar deneyimlerinden öğrenir ve en iyi aksiyonları seçer
    /// </summary>
    public class QLearning : MonoBehaviour
    {
        [Header("Q-Learning Parametreleri")]
        [Range(0f, 1f)]
        public float learningRate = 0.3f;      // Öğrenme hızı (alpha) - ARTTIRILDI
        
        [Range(0f, 1f)]
        public float discountFactor = 0.95f;   // Gelecek ödüllerin değeri (gamma) - ARTTIRILDI
        
        [Range(0f, 1f)]
        public float epsilon = 0.3f;           // Exploration rate (keşif oranı) - ARTTIRILDI
        
        // Q-Table: State-Action çiftleri için değer tablosu
        private Dictionary<string, float[]> qTable = new Dictionary<string, float[]>();
        
        // Aksiyonlar
        public enum Action
        {
            MoveForward,
            MoveBackward,
            TurnLeft,
            TurnRight,
            CollectResource,
            Idle
        }
        
        public int numberOfActions = 6;
        
        private string currentState;
        private Action lastAction;
        private float totalReward = 0f;
        
        /// <summary>
        /// Mevcut duruma göre en iyi aksiyonu seç
        /// Epsilon-greedy stratejisi kullanılır
        /// </summary>
        public Action ChooseAction(string state)
        {
            // State null veya boş kontrolü
            if (string.IsNullOrEmpty(state))
            {
                state = "DEFAULT_STATE_N";
            }
            
            currentState = state;
            
            // Q-table'da bu state yoksa ekle
            if (!qTable.ContainsKey(state))
            {
                qTable[state] = new float[numberOfActions];
                for (int i = 0; i < numberOfActions; i++)
                {
                    qTable[state][i] = 0f;
                }
            }
            
            // Epsilon-greedy: Bazen rastgele seç (exploration), çoğunlukla en iyiyi seç (exploitation)
            if (Random.value < epsilon)
            {
                // Exploration: Rastgele aksiyon
                lastAction = (Action)Random.Range(0, numberOfActions);
            }
            else
            {
                // Exploitation: En yüksek Q-değerine sahip aksiyon
                float maxQ = float.MinValue;
                int bestAction = 0;
                
                for (int i = 0; i < numberOfActions; i++)
                {
                    if (qTable[state][i] > maxQ)
                    {
                        maxQ = qTable[state][i];
                        bestAction = i;
                    }
                }
                
                lastAction = (Action)bestAction;
            }
            
            return lastAction;
        }
        
        /// <summary>
        /// Alınan aksiyondan sonra Q-değerlerini güncelle
        /// </summary>
        public void UpdateQValue(string newState, float reward)
        {
            // State null veya boş kontrolü
            if (string.IsNullOrEmpty(newState))
            {
                newState = "DEFAULT_STATE_N";
            }
            
            if (string.IsNullOrEmpty(currentState))
            {
                currentState = "DEFAULT_STATE_N";
            }
            
            totalReward += reward;
            
            // Yeni state için Q-table kontrolü
            if (!qTable.ContainsKey(newState))
            {
                qTable[newState] = new float[numberOfActions];
            }
            
            // Current state için Q-table kontrolü
            if (!qTable.ContainsKey(currentState))
            {
                qTable[currentState] = new float[numberOfActions];
            }
            
            // Yeni state'deki maksimum Q-değerini bul
            float maxFutureQ = float.MinValue;
            for (int i = 0; i < numberOfActions; i++)
            {
                if (qTable[newState][i] > maxFutureQ)
                {
                    maxFutureQ = qTable[newState][i];
                }
            }
            
            // Q-learning formülü: Q(s,a) = Q(s,a) + α * (reward + γ * max(Q(s',a')) - Q(s,a))
            int actionIndex = (int)lastAction;
            float currentQ = qTable[currentState][actionIndex];
            float newQ = currentQ + learningRate * (reward + discountFactor * maxFutureQ - currentQ);
            
            qTable[currentState][actionIndex] = newQ;
        }
        
        /// <summary>
        /// State'i string'e çevir (basitleştirilmiş)
        /// </summary>
        public string GetStateString(float[] sensorData, bool hasResource)
        {
            // Sensor data null veya boş kontrolü
            if (sensorData == null || sensorData.Length == 0)
            {
                return "DEFAULT_STATE_N"; // Varsayılan state
            }
            
            string state = "";
            
            // Sensor verilerini kategorilere ayır
            foreach (float sensor in sensorData)
            {
                if (sensor < 0.3f)
                    state += "C"; // Close (yakın)
                else if (sensor < 0.7f)
                    state += "M"; // Medium (orta)
                else
                    state += "F"; // Far (uzak)
            }
            
            // Kaynak taşıyor mu?
            state += hasResource ? "R" : "N";
            
            // Boş string kontrolü
            if (string.IsNullOrEmpty(state))
            {
                state = "DEFAULT_STATE_N";
            }
            
            return state;
        }
        
        /// <summary>
        /// Toplam ödülü al
        /// </summary>
        public float GetTotalReward()
        {
            return totalReward;
        }
        
        /// <summary>
        /// Ödülü sıfırla (yeni episode için)
        /// </summary>
        public void ResetReward()
        {
            totalReward = 0f;
        }
        
        /// <summary>
        /// Q-Table boyutunu al (öğrenme ilerlemesi için)
        /// </summary>
        public int GetQTableSize()
        {
            return qTable.Count;
        }
    }
}


using UnityEngine;

namespace ZekiArena.AI
{
    /// <summary>
    /// A* algoritması için grid node sınıfı
    /// Her node arena'daki bir kareyi temsil eder
    /// </summary>
    public class Node
    {
        public int gridX;           // Grid'deki X pozisyonu
        public int gridY;           // Grid'deki Y pozisyonu
        public bool walkable;       // Yürünebilir mi?
        public Vector3 worldPosition; // Dünya koordinatları
        
        // A* algoritması için değerler
        public int gCost;  // Başlangıçtan bu node'a olan maliyet
        public int hCost;  // Bu node'dan hedefe olan tahmini maliyet
        public Node parent; // Path'i takip etmek için parent node
        
        public int fCost 
        { 
            get { return gCost + hCost; } 
        }
        
        public Node(bool _walkable, Vector3 _worldPos, int _gridX, int _gridY)
        {
            walkable = _walkable;
            worldPosition = _worldPos;
            gridX = _gridX;
            gridY = _gridY;
        }
    }
}


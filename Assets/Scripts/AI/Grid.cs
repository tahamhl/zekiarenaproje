using UnityEngine;
using System.Collections.Generic;

namespace ZekiArena.AI
{
    /// <summary>
    /// Arena için 2D grid sistemi
    /// A* pathfinding için kullanılır
    /// </summary>
    public class Grid : MonoBehaviour
    {
        public LayerMask unwalkableMask; // Yürünemeyen objeler (duvarlar)
        public Vector2 gridWorldSize;    // Grid'in toplam büyüklüğü
        public float nodeRadius;         // Her node'un yarıçapı
        
        Node[,] grid;
        float nodeDiameter;
        int gridSizeX, gridSizeY;
        
        public List<Node> path; // Hesaplanan path
        
        void Awake()
        {
            nodeDiameter = nodeRadius * 2;
            gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter);
            gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter);
            CreateGrid();
        }
        
        public int MaxSize
        {
            get { return gridSizeX * gridSizeY; }
        }
        
        /// <summary>
        /// Grid'i oluştur - her pozisyonda node yerleştir
        /// </summary>
        void CreateGrid()
        {
            grid = new Node[gridSizeX, gridSizeY];
            Vector3 worldBottomLeft = transform.position - Vector3.right * gridWorldSize.x / 2 - Vector3.forward * gridWorldSize.y / 2;
            
            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    Vector3 worldPoint = worldBottomLeft + Vector3.right * (x * nodeDiameter + nodeRadius) + Vector3.forward * (y * nodeDiameter + nodeRadius);
                    bool walkable = !(Physics.CheckSphere(worldPoint, nodeRadius, unwalkableMask));
                    grid[x, y] = new Node(walkable, worldPoint, x, y);
                }
            }
        }
        
        /// <summary>
        /// Dünya pozisyonundan node bul
        /// </summary>
        public Node NodeFromWorldPoint(Vector3 worldPosition)
        {
            float percentX = (worldPosition.x + gridWorldSize.x / 2) / gridWorldSize.x;
            float percentY = (worldPosition.z + gridWorldSize.y / 2) / gridWorldSize.y;
            percentX = Mathf.Clamp01(percentX);
            percentY = Mathf.Clamp01(percentY);
            
            int x = Mathf.RoundToInt((gridSizeX - 1) * percentX);
            int y = Mathf.RoundToInt((gridSizeY - 1) * percentY);
            return grid[x, y];
        }
        
        /// <summary>
        /// Bir node'un komşularını bul (8 yön)
        /// </summary>
        public List<Node> GetNeighbours(Node node)
        {
            List<Node> neighbours = new List<Node>();
            
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    if (x == 0 && y == 0)
                        continue;
                    
                    int checkX = node.gridX + x;
                    int checkY = node.gridY + y;
                    
                    if (checkX >= 0 && checkX < gridSizeX && checkY >= 0 && checkY < gridSizeY)
                    {
                        neighbours.Add(grid[checkX, checkY]);
                    }
                }
            }
            
            return neighbours;
        }
        
        /// <summary>
        /// Hesaplanan path'i al
        /// </summary>
        public List<Node> GetPath()
        {
            return path;
        }
        
        /// <summary>
        /// Grid'i görselleştir (Debug için)
        /// </summary>
        void OnDrawGizmos()
        {
            Gizmos.DrawWireCube(transform.position, new Vector3(gridWorldSize.x, 1, gridWorldSize.y));
            
            if (grid != null)
            {
                foreach (Node n in grid)
                {
                    Gizmos.color = (n.walkable) ? Color.white : Color.red;
                    Gizmos.DrawCube(n.worldPosition, Vector3.one * (nodeDiameter - 0.1f));
                }
            }
            
            // Path'i çiz (varsa)
            if (path != null && path.Count > 0)
            {
                for (int i = 0; i < path.Count - 1; i++)
                {
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawLine(path[i].worldPosition, path[i + 1].worldPosition);
                }
            }
        }
    }
}


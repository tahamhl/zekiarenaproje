using UnityEngine;

namespace ZekiArena.Utils
{
    /// <summary>
    /// Basit kamera kontrolcüsü
    /// WASD + Mouse ile kamera kontrolü
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Hareket Ayarları")]
        public float moveSpeed = 20f;
        public float fastMoveSpeed = 40f;
        public float rotationSpeed = 2f;
        public float zoomSpeed = 10f;
        
        [Header("Limitler")]
        public float minHeight = 5f;
        public float maxHeight = 50f;
        
        private float currentSpeed;
        private bool rightMousePressed = false;
        
        void Update()
        {
            HandleMovement();
            HandleRotation();
            HandleZoom();
        }
        
        /// <summary>
        /// Kamera hareketi
        /// </summary>
        void HandleMovement()
        {
            // Shift basılıysa hızlı hareket
            currentSpeed = Input.GetKey(KeyCode.LeftShift) ? fastMoveSpeed : moveSpeed;
            
            Vector3 moveDirection = Vector3.zero;
            
            if (Input.GetKey(KeyCode.W))
                moveDirection += transform.forward;
            
            if (Input.GetKey(KeyCode.S))
                moveDirection -= transform.forward;
            
            if (Input.GetKey(KeyCode.A))
                moveDirection -= transform.right;
            
            if (Input.GetKey(KeyCode.D))
                moveDirection += transform.right;
            
            // Y eksenini sıfırla (düz hareket)
            moveDirection.y = 0;
            moveDirection.Normalize();
            
            transform.position += moveDirection * currentSpeed * Time.deltaTime;
            
            // Yükseklik limiti
            Vector3 pos = transform.position;
            pos.y = Mathf.Clamp(pos.y, minHeight, maxHeight);
            transform.position = pos;
        }
        
        /// <summary>
        /// Kamera rotasyonu (sağ tık + mouse)
        /// </summary>
        void HandleRotation()
        {
            if (Input.GetMouseButtonDown(1))
            {
                rightMousePressed = true;
                Cursor.lockState = CursorLockMode.Locked;
            }
            
            if (Input.GetMouseButtonUp(1))
            {
                rightMousePressed = false;
                Cursor.lockState = CursorLockMode.None;
            }
            
            if (rightMousePressed)
            {
                float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
                float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;
                
                transform.Rotate(Vector3.up, mouseX, Space.World);
                transform.Rotate(Vector3.left, mouseY, Space.Self);
                
                // Pitch limitini uygula
                Vector3 rot = transform.eulerAngles;
                if (rot.x > 180)
                    rot.x -= 360;
                rot.x = Mathf.Clamp(rot.x, -80, 80);
                transform.eulerAngles = rot;
            }
        }
        
        /// <summary>
        /// Zoom (mouse wheel)
        /// </summary>
        void HandleZoom()
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            
            if (scroll != 0)
            {
                Vector3 pos = transform.position;
                pos += transform.forward * scroll * zoomSpeed;
                pos.y = Mathf.Clamp(pos.y, minHeight, maxHeight);
                transform.position = pos;
            }
        }
    }
}


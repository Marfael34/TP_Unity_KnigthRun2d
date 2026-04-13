using UnityEngine;
using UnityEngine.InputSystem;


namespace KnightRun2D
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Mouvement")]
        public float moveSpeed = 7f;      
        public float jumpForce = 12f;
        private bool isGrounded = false;  
        private float horizontalInput;

        [Header("Inventaire & UI")]
        public bool isPossessedKey = false;
        
        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void Update()
        {
            // Saut
            bool jumpInput = Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame;
            if (jumpInput && isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                isGrounded = false; 
            }
        }

        void FixedUpdate()
        {
            if (Keyboard.current == null) return;

            // 1. Lire les touches
            horizontalInput = 0f;
            if (Keyboard.current.aKey.isPressed)
            {
                horizontalInput -= 1f;
                spriteRenderer.flipX = true;
            }
            if (Keyboard.current.dKey.isPressed )
            {
                horizontalInput += 1f;
                spriteRenderer.flipX = false;
            }
            
            rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
        }
        
        void OnCollisionStay2D(Collision2D collision)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f) 
                {
                    isGrounded = true;
                    break;
                }
            }
        }

        void OnCollisionExit2D(Collision2D collision)
        {
            isGrounded = false;
        }
    }
}
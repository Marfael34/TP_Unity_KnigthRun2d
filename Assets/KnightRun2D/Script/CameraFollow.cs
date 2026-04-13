using UnityEngine;

namespace KnightRun2D
{
    public class CameraFollow : MonoBehaviour
    {
        [Header("Cible")]
        public Transform player;

        [Header("Zone Morte (Bordures)")]
        public Vector2 margin;        // Distance avant que la caméra ne bouge
        public float smoothing = 5f;  // Souplesse du mouvement

        [Header("Limites de la Map")]
        public bool useLimits = true; // Cocher pour activer les limites
        public Vector2 minBounds;     // Coordonnées X et Y minimum
        public Vector2 maxBounds;     // Coordonnées X et Y maximum

        void LateUpdate()
        {
            if (player == null) return;

            Vector3 targetPosition = transform.position;

            // 1. Logique de la bordure (Dead Zone)
            float deltaX = player.position.x - transform.position.x;
            float deltaY = player.position.y - transform.position.y;

            if (Mathf.Abs(deltaX) > margin.x)
            {
                targetPosition.x += deltaX - (margin.x * Mathf.Sign(deltaX));
            }

            if (Mathf.Abs(deltaY) > margin.y)
            {
                targetPosition.y += deltaY - (margin.y * Mathf.Sign(deltaY));
            }

            // 2. Application des limites (Clamp)
            if (useLimits)
            {
                targetPosition.x = Mathf.Clamp(targetPosition.x, minBounds.x, maxBounds.x);
                targetPosition.y = Mathf.Clamp(targetPosition.y, minBounds.y, maxBounds.y);
            }

            // 3. Appliquer le mouvement fluide
            // On garde le Z de la caméra (souvent -10)
            targetPosition.z = transform.position.z; 
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothing * Time.deltaTime);
        }

        private void OnDrawGizmos()
        {
            // Dessine la zone morte en jaune
            Gizmos.color = Color.yellow;
            Vector3 center = transform.position;
            center.z = 0;
            Gizmos.DrawWireCube(center, new Vector3(margin.x * 2, margin.y * 2, 0.1f));

            // Dessine les limites de la map en rouge si activé
            if (useLimits)
            {
                Gizmos.color = Color.red;
                Vector3 limitCenter = new Vector3((minBounds.x + maxBounds.x) / 2, (minBounds.y + maxBounds.y) / 2, 0);
                Vector3 limitSize = new Vector3(maxBounds.x - minBounds.x, maxBounds.y - minBounds.y, 0.1f);
                Gizmos.DrawWireCube(center, limitSize);
            }
        }
    }
}
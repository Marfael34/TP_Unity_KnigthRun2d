using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using Scene = UnityEngine.SceneManagement.Scene;

namespace KnightRun2D
{
    public  class KillerPlayer : MonoBehaviour
    {
        // si on utilise pas le scene loader
        // public GameObject Player;
        // public Transform respawnpoint;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                Scene currentScene =  SceneManager.GetActiveScene();
                SceneManager.LoadScene(currentScene.name);
                // Player.transform.position = respawnpoint.position;
            }
        }
    }
}

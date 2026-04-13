using TMPro;
using Unity.VisualScripting;
using UnityEngine;

namespace KnightRun2D
{
    public class Collectible : MonoBehaviour
    {
        // initialisation des variable 
        private static int totalCoins;
        private static int currentCoin;
        private static int totalPotions;
        private static int currentPotion;
        private static int totalKey;
        private static int currentKey;
        
        private static GameObject Key;
        private static TextMeshProUGUI uiText;
    
    
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (uiText == null) 
            {
                Key = GameObject.FindGameObjectWithTag("Key");
                if (Key != null) 
                {
                    Key.GetComponent<SpriteRenderer>().enabled = false;
                }
                
                totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;
                totalPotions = GameObject.FindGameObjectsWithTag("Potion").Length;
                totalKey = GameObject.FindGameObjectsWithTag("Key").Length;
                
                currentCoin = 0;
                currentPotion = 0;
                currentKey = 0;
                
                // On stocke directement le composant TextMeshProUGUI pour plus de performance
                GameObject nbObj = GameObject.FindGameObjectWithTag("NbCollectible");
                if (nbObj != null)
                {
                    uiText = nbObj.GetComponent<TextMeshProUGUI>();
                    MettreAJourTexte(); // On affiche le score initial (0)
                }
            }
        }

        // Update is called once per frame
        void Update()
        {
            // si on a ramassé toute les postions on réaffiche la clé
            if (currentCoin == totalCoins && currentPotion == totalPotions && Key != null)
            {
                Key.GetComponent<SpriteRenderer>().enabled = true;
            }
            
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            // si le player touche un objet collectible 
            if (other.CompareTag("Player"))
            {
                // on incrémente de 1 dès qu'un object est collecté 
                if (gameObject.CompareTag("Coin"))
                {
                    currentCoin++;
                    
                } else if (gameObject.CompareTag("Potion"))
                {
                    currentPotion++;
                }
                else if (gameObject.CompareTag("Key"))
                {
                    currentKey++;
                    PlayerController pc = other.GetComponent<PlayerController>();
                    pc.isPossessedKey= true;
                    Debug.Log("Key collected");
                }
                
                // on met a jour l'affichage
                MettreAJourTexte();
                
                // Destroy the collectible
                Destroy(gameObject);
                
            }
        }
        
        // réécrit le text dans l'IU 
        private void MettreAJourTexte()
        {
            if (uiText != null)
            {
                uiText.text = $"Coins: {currentCoin}/{totalCoins} | Potions: {currentPotion}/{totalPotions} | Key: {currentKey}/{totalKey}";
            }
        }

        
    }
}

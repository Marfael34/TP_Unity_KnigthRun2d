using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Door : MonoBehaviour
{
    [Header("UI Settings")]
    public GameObject SceneHUD2; 
    public TextMeshProUGUI uiText;     
    
    private Coroutine messageCoroutine;

    void Start()
    {
        // Sécurité au cas où
        HideMessage();
    }

    // Se déclenche automatiquement quand l'objet est activé ou que la scène change
    void OnEnable()
    {
        HideMessage();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // On vérifie si c'est le joueur
        if (collision.gameObject.CompareTag("Player"))
        {
            // IMPORTANT : On cherche le script SUR le joueur (collision.gameObject)
            // Remplace "PlayerController" par le nom exact de ton script si différent
            var pc = collision.gameObject.GetComponent<KnightRun2D.PlayerController>();

            if (pc != null)
            {
                // Pas de clé :
                if (!pc.isPossessedKey)
                {
                    //  On affiche le message
                    if (messageCoroutine != null) StopCoroutine(messageCoroutine);
                    messageCoroutine = StartCoroutine(DisplayMessage("Cette porte est verrouillée !", 3f));
                }
                else
                {
                    // On a la clé : On change de niveau
                    string currentScene = SceneManager.GetActiveScene().name;
                    
                    if (currentScene == "level_1")
                    {
                        SceneManager.LoadScene("level_2");
                        pc.isPossessedKey = false;
                    }
                    else if (currentScene == "level_2")
                    {
                        pc.isPossessedKey = false;
                        SceneManager.LoadScene("Win");
                    }
                    
                }
            }
        }
    }

    private void HideMessage()
    {
        if (SceneHUD2 != null)
            SceneHUD2.SetActive(false);
    }

    IEnumerator DisplayMessage(string text, float delay)
    {
        uiText.text = text;
        SceneHUD2.SetActive(true);
            
        yield return new WaitForSeconds(delay);
            
        SceneHUD2.SetActive(false);
    }
}
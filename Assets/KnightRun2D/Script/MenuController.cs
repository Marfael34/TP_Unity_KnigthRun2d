using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KnightRun2D
{
    public class MenuController : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button quitButton; // NOUVEAU : La référence pour ton bouton quitter

        private void Awake()
        {
            if (playButton != null)
                playButton.onClick.AddListener(HandlerPlayClick);

            // NOUVEAU : On écoute le clic sur le bouton quitter
            if (quitButton != null)
                quitButton.onClick.AddListener(HandlerQuitClick); 
        }

        private void HandlerPlayClick()
        {
            SceneManager.LoadScene("level_1");
        }

        // NOUVEAU : La fonction pour quitter
        private void HandlerQuitClick()
        {
            // 1. Ça, c'est la ligne officielle qui fermera ton jeu une fois qu'il sera exporté (build) en .exe ou autre.
            Application.Quit(); 

            // 2. Ça, c'est la petite magie pour que le bouton "Play" de l'éditeur Unity se désactive tout seul quand tu testes !
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
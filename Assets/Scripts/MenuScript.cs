using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scripts
{
    public class MenuScript : MonoBehaviour
    {
        public void StartGame(int id)
        {
            SceneManager.LoadSceneAsync(id);
        }

        public void Exit()
        {
            Application.Quit();
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

    }
}
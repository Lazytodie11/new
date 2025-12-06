using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.GameEnd
{
    public class GameOverUI : MonoBehaviour
    {
        
        public void OnRetryButtonClicked()
        {
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            
        }
    }
}

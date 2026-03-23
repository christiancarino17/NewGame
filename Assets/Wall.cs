using UnityEngine;
using UnityEngine.SceneManagement;
public class Wall : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Player")
        {
            RestartLevel();
        }
    }
   
    void RestartLevel() 
      {
          SceneManager.LoadScene(SceneManager.GetActiveScene().name);
      }
      
      public void Die()
      {
          SceneManager.LoadScene("Game Over");
      } 
      
    

}

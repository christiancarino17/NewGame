using UnityEngine;

public class EndTrigger : MonoBehaviour
{
   public GameObject jumpscareUI;

   void OnTriggerEnter2D(Collider2D collision)
   {
      Debug.Log("TRIGGERED");

      if (collision.CompareTag("Player"))
      {
         Debug.Log("PLAYER HIT");
         
         jumpscareUI.SetActive(true);
         Time.timeScale = 0f;
      }

   }

}

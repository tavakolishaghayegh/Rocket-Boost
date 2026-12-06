using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    private void OnCollisionEnter(Collision other) {

    switch (other.gameObject.tag)
    {
      case "Friendly":
         Debug.Log("everything is looking good!");
         break;
      case"Finish":
         Debug.Log("You're all done, welcome to our country");
         break;
      case"Fuel":
         Debug.Log("Why did you pick me up, I'm not in this game");
         break;
         default:
         Debug.Log("You crashed");
         break;
    }
      
    } 
}


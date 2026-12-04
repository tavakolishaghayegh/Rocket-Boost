using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction Thrust;
      [SerializeField] float thrustStrength=100f;
     Rigidbody myRigidbody;


  void Start()
  {
    myRigidbody=GetComponent<Rigidbody>();
  }

  private void OnEnable() {
        Thrust.Enable();
    }
  void FixedUpdate()  
  
  {
        if (Thrust.IsPressed())
        {
            myRigidbody.AddRelativeForce(Vector3.up * thrustStrength*Time.fixedDeltaTime);
            
        }
  }

}

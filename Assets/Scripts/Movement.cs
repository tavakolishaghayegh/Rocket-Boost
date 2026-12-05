using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction Thrust;
     [SerializeField] InputAction Rotation;
    [SerializeField] float thrustStrength=100f;
     Rigidbody myRigidbody;


  void Start()
  {
    myRigidbody=GetComponent<Rigidbody>();
  }

  private void OnEnable() {
        Thrust.Enable();
        Rotation.Enable();
    }
  void FixedUpdate()

  {
    ProcessThrust();
    ProcessRotation();
  }

  private void ProcessThrust()
  {
    if (Thrust.IsPressed())
    {
      myRigidbody.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);

    }
  }
   private void ProcessRotation()
    {
       float rotationInput = Rotation.ReadValue<float>();
       Debug.Log("here is our rotation value:" +rotationInput);
    }
}

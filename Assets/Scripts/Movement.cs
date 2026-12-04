using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction Thrust;

    private void OnEnable() {
        Thrust.Enable();
    }
  void Update()
  {
        if (Thrust.IsPressed())
        {
            Debug.Log("yes");
            
        }
  }

}

using UnityEngine;
using UnityEngine.InputSystem;


public class Movement : MonoBehaviour
{
    [SerializeField] InputAction Thrust;
    [SerializeField] InputAction Rotation;
    [SerializeField] float thrustStrength=100f;
    [SerializeField] float rotationStrength = 100f;
    [SerializeField] AudioClip mainEngineSFX;
    [SerializeField] ParticleSystem mainEngineParticles;
    [SerializeField]ParticleSystem rightThrustParticles;
    [SerializeField]ParticleSystem LeftThrustParticles;
    Rigidbody myRigidbody;
    AudioSource audioSource;


  void Start()
  {
    myRigidbody=GetComponent<Rigidbody>();
    audioSource=GetComponent<AudioSource>();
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
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(mainEngineSFX);
                
            }
            if(!mainEngineParticles.isPlaying)
            {
                mainEngineParticles.Play();
                
            }
            
      

    }
        else
        {
            audioSource.Stop(); 
            mainEngineParticles.Stop();
        }
  }
   private void ProcessRotation()
    {
       float rotationInput = Rotation.ReadValue<float>();
       
       if(rotationInput < 0)
        {
            ApplyRotation(rotationStrength);
            if(!rightThrustParticles.isPlaying)
            {
                LeftThrustParticles.Stop();
                rightThrustParticles.Play();
                
            }
        }
        else if(rotationInput > 0)
        {
            ApplyRotation(-rotationStrength);
            if(!LeftThrustParticles.isPlaying)
            {
                rightThrustParticles.Stop();
                LeftThrustParticles.Play();
                
            }
        }
        else
        {
            rightThrustParticles.Stop();
            LeftThrustParticles.Stop();
        }

    }
    private void ApplyRotation(float rotationThisFrame)
    {
        myRigidbody.freezeRotation=true;
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
         myRigidbody.freezeRotation=false;
    }

}

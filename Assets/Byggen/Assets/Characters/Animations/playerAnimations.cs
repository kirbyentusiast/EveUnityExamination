using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerAnimations : MonoBehaviour
{
    [FormerlySerializedAs("PlayerInput")] public InputActionAsset playerInput;
    public Animator playerAnimator;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerInput.FindAction("Move").IsPressed())
        {
            playerAnimator.SetBool("walk", true);
        }
        else
        {
            playerAnimator.SetBool("walk", false);
        }
        
        if (playerInput.FindAction("Jump").IsPressed())
        {
            playerAnimator.SetBool("jump", true);
        }
        else
        {
            playerAnimator.SetBool("jump", false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

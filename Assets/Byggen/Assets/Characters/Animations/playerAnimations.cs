using UnityEngine;
using UnityEngine.InputSystem;

public class playerAnimations : MonoBehaviour
{
    public InputActionAsset PlayerInput;
    public Animator playerAnimator;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (PlayerInput.FindAction("Move").IsPressed())
        {
            playerAnimator.SetBool("walk", true);
        }
        else
        {
            playerAnimator.SetBool("walk", false);
        }
        
        if (PlayerInput.FindAction("Jump").IsPressed())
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

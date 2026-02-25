using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    Animator anim;
    float speed;

    private void Start()
    {
        anim = GetComponent<Animator>();
        anim.SetFloat("Speed", speed);
    }
}

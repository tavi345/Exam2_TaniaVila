using UnityEngine;
using UnityEngine.InputSystem;

public class type : MonoBehaviour
{
    private Animator anim;
    public float contador = 0f;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            contador += 1;
        }

        
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            contador -= 1; ;
        }

        Actualitzar();
    }

    void Actualitzar()
    {
        if (anim == null) return;
        anim.SetLayerWeight(1, contador);
    }
}

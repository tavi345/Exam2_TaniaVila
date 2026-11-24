using UnityEngine;
using UnityEngine.InputSystem;

public class persona : MonoBehaviour
{
    private Animator animador;

    void Start()
    {
        animador = GetComponent<Animator>();
    }

    private void Update()
    {


        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {

            animador.SetTrigger("sienta");

        }
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {

            animador.SetTrigger("levanta");

        }
    }

}

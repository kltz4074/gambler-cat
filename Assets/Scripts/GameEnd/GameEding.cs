using UnityEngine;

public class GameEding : MonoBehaviour
{
    public Animator gameEndingAnimator;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameEndingAnimator.SetTrigger("playerFinished");
        }
    }


}

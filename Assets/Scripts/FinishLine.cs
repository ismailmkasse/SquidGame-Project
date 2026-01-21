using UnityEngine;

public class FinishLine : MonoBehaviour
{
    public RedGreenManager manager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            manager.Win();
        }
    }
}

using UnityEngine;

public class DollHeadController : MonoBehaviour
{
    public Transform head;      // tu peux laisser vide dans l'Inspector
    public float turnSpeed = 4f;

    Quaternion forwardRot;
    Quaternion watchRot;

    void Awake()
    {
        // Si head n'est pas assigné, on essaie de récupérer le bone via Animator
        if (head == null)
        {
            var anim = GetComponentInChildren<Animator>();
            if (anim != null)
                head = anim.GetBoneTransform(HumanBodyBones.Head);
        }

        // Si trouvé, on mémorise la rotation de base du modèle
        if (head != null)
        {
            forwardRot = head.localRotation;
            watchRot = forwardRot * Quaternion.Euler(0, 180, 180);
        }
        else
        {
            Debug.LogError("DollHeadController: head n'est pas assigné (pas trouvé via Animator).");
        }
    }

    public void LookAtPlayer()
    {
        if (head == null) return;
        head.localRotation = Quaternion.Lerp(head.localRotation, watchRot, Time.deltaTime * turnSpeed);
    }

    public void LookForward()
    {
        if (head == null) return;
        head.localRotation = Quaternion.Lerp(head.localRotation, forwardRot, Time.deltaTime * turnSpeed);
    }
}

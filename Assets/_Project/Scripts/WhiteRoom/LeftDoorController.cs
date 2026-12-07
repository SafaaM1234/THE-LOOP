using UnityEngine;
using System.Collections;

public class LeftDoorController : MonoBehaviour, IInteractable
{
    [Header("Door Animation")]
    public float openDistance = 2f;
    public float openSpeed = 2f;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    private bool isOpen = false;
    private bool isMoving = false;

    void Start()
    {
        // Position initiale de la porte
        closedPosition = transform.position;

        // Déplacement selon l'axe Z global
        openPosition = closedPosition + Vector3.forward * openDistance;
    }

    public void Interact()
    {
        if (isMoving)
            return;

        isOpen = !isOpen;

        StartCoroutine(AnimateDoor());
    }

    public string Prompt => isOpen ? "Fermer la porte" : "Ouvrir la porte";
    public void Interact(Interactor interactor) => Interact();

    IEnumerator AnimateDoor()
    {
        isMoving = true;

        Vector3 targetPosition = isOpen
            ? openPosition
            : closedPosition;

        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                openSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = targetPosition;

        isMoving = false;
    }
}

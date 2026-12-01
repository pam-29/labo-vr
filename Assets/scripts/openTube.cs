using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class VitrineOuverture : MonoBehaviour
{
    public Transform clocheOuvrante;
    public XRBaseInteractable champignonInteractable;

    public AudioSource musiqueOuvertureTube;

    public GameObject menuDepartCanvas;

    public float delaiAvantOuverture = 3f;
    public float hauteurOuverture = 0.8f;
    public float vitesseOuverture = 1.5f;

    private Vector3 positionFermee;
    private Vector3 positionOuverte;
    private bool initialise = false;
    private bool experienceDemarree = false;

    void OnEnable()
    {
        experienceDemarree = false;

        if (champignonInteractable != null)
        {
            champignonInteractable.enabled = false;
        }

        if (clocheOuvrante != null)
        {
            if (!initialise)
            {
                positionFermee = clocheOuvrante.localPosition;
                positionOuverte = positionFermee + new Vector3(0f, hauteurOuverture, 0f);
                initialise = true;
            }

            clocheOuvrante.localPosition = positionFermee;
            StopAllCoroutines();
        }

        if (menuDepartCanvas != null)
        {
            menuDepartCanvas.SetActive(true);
        }
        else
        {
            DemarrerExperience();
        }
    }

    public void DemarrerExperience()
    {
        if (experienceDemarree) return;
        experienceDemarree = true;

        if (menuDepartCanvas != null)
        {
            menuDepartCanvas.SetActive(false);
        }

        if (clocheOuvrante != null)
        {
            StartCoroutine(OuvrirApresDelai());
        }
    }

    private IEnumerator OuvrirApresDelai()
    {
        yield return new WaitForSeconds(delaiAvantOuverture);

        if (musiqueOuvertureTube != null)
        {
            musiqueOuvertureTube.Play();
        }

        float progression = 0f;
        while (progression < 1f)
        {
            progression += Time.deltaTime * vitesseOuverture;
            clocheOuvrante.localPosition = Vector3.Lerp(positionFermee, positionOuverte, progression);
            yield return null;
        }

        if (champignonInteractable != null)
        {
            champignonInteractable.enabled = true;
        }
    }
}
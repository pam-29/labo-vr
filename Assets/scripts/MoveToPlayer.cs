using UnityEngine;

public class MoveToPlayer : MonoBehaviour
{
    [SerializeField] private Transform joueur;
    [SerializeField] private AudioSource sonArrivee;
    [SerializeField] private float vitesse = 2f;
    [SerializeField] private float distanceArrivee = 0.3f;

    private bool enDeplacement = false;
    private bool sonJoue = false;

    public void SeDeplacerVersJoueur()
    {
        if (enDeplacement) return;
        enDeplacement = true;
        sonJoue = false;
    }

    private void Update()
    {
        if (!enDeplacement || joueur == null) return;

        transform.position = Vector3.MoveTowards(transform.position, joueur.position, vitesse * Time.deltaTime);

        float distance = Vector3.Distance(transform.position, joueur.position);

        if (distance <= distanceArrivee && !sonJoue)
        {
            sonJoue = true;
            enDeplacement = false;

            if (sonArrivee != null)
            {
                sonArrivee.Play();
            }
        }
    }
}

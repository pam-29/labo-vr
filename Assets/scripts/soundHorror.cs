using System.Collections;
using UnityEngine;

public class AmbianceAleatoire : MonoBehaviour
{
    [Header("Sources Audio")]
    public AudioSource sourceCri;     // Glisser l'objet "Son_Cri" ici

    [Header("Réglages cri au loin (de temps en temps)")]
    public float delaiCriMin = 30f;     
    public float delaiCriMax = 120f;    

    void Start()
    {

        if (sourceCri != null)
            StartCoroutine(JouerCriEnBoucle());
    }

    private IEnumerator JouerCriEnBoucle()
    {
        while (true)
        {
            float attente = Random.Range(delaiCriMin, delaiCriMax);
            yield return new WaitForSeconds(attente);

            if (sourceCri.clip != null && !sourceCri.isPlaying)
                sourceCri.PlayOneShot(sourceCri.clip);
        }
    }
}
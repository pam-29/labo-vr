using UnityEngine;
using System.Collections;

public class ScreamerVR : MonoBehaviour
{
    public GameObject monstre; 
    public AudioSource cri;    
    public float delaiMin = 20f;
    public float delaiMax = 40f;
    public float duree = 1f;

    void Start()
    {
        monstre.SetActive(false);
        Invoke(nameof(Declencher), Random.Range(delaiMin, delaiMax));
    }

    void Declencher()
    {
        StartCoroutine(Apparaitre());
    }

    IEnumerator Apparaitre()
    {
        monstre.SetActive(true);
        if (cri != null) cri.Play();
        yield return new WaitForSeconds(duree);
        monstre.SetActive(false);
    }
}
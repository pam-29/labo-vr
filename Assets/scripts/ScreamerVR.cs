using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ScreamerVR : MonoBehaviour
{
    public GameObject monstre;
    public AudioSource cri;
    public float delaiMin = 20f;
    public float delaiMax = 40f;
    public float dureeSecours = 1.5f;

    public GameObject champignon;
    public float delaiChampignon = 3f;
    public string nomSceneSuivante = "franck";


    public AudioSource sonChampignon;
    public float delaiAvantSceneSuivante = 2f;

    void Start()
    {
        if (monstre != null) monstre.SetActive(false);
        if (champignon != null) champignon.SetActive(false);
        Invoke(nameof(Declencher), Random.Range(delaiMin, delaiMax));
    }

    void Declencher()
    {
        StartCoroutine(Apparaitre());
    }

    IEnumerator Apparaitre()
    {
        if (monstre != null) monstre.SetActive(true);

        if (cri != null && cri.clip != null)
        {
            cri.Play();
            yield return null;
            yield return new WaitWhile(() => cri.isPlaying);
        }
        else
        {
            yield return new WaitForSeconds(dureeSecours);
        }

        if (monstre != null) monstre.SetActive(false);

        yield return new WaitForSeconds(delaiChampignon);
        if (champignon != null) champignon.SetActive(true);
    }

    public void AllerSceneFranck()
    {
        StartCoroutine(ChangeScene());
    }

    private IEnumerator ChangeScene()
    {
        if (sonChampignon != null)
        {
            sonChampignon.Play();
        }

        yield return new WaitForSeconds(delaiAvantSceneSuivante);

        SceneManager.LoadScene("franck");
    }
}
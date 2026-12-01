using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SpaceTransitionChampi2 : MonoBehaviour
{
    public string nextSceneName = "foret";
    [SerializeField] private float delaiAvantScene = 1f;

    private AudioSource audioSource;

    private void Awake()
    {
        GameObject gm = GameObject.Find("GameManager");
        if (gm != null)
        {
            audioSource = gm.GetComponent<AudioSource>();
        }
    }

    public void AllerSceneForet()
    {
        Debug.Log("AllerSceneForet appelé, audioSource = " + (audioSource != null));
        if (audioSource != null)
        {
            audioSource.Play();
        }
        StartCoroutine(AttendreEtChangerScene());
    }

    private IEnumerator AttendreEtChangerScene()
    {
        yield return new WaitForSeconds(delaiAvantScene);
        SceneManager.LoadScene(nextSceneName);
    }
}
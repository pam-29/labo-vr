using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SpaceTransitionChampi2 : MonoBehaviour
{
    public string nextSceneName = "foret";

    public void AllerSceneForet() {
        SceneManager.LoadScene(nextSceneName);
    }
}
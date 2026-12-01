using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class Final : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject ecranVideo;

    public GameObject environnementScene;
    public GameObject lumierePrincipale;
    public GameObject tunnelLumineuxEspace;
    public GameObject texteFinCanvas;

    public float delaiApresVideo = 5f;

    void Start()
    {
        if (texteFinCanvas != null) texteFinCanvas.SetActive(false);
        if (tunnelLumineuxEspace != null) tunnelLumineuxEspace.SetActive(false);

        if (videoPlayer != null)
        {
            videoPlayer.isLooping = false;
            videoPlayer.loopPointReached += SurFinVideo;
        }
    }

    private void SurFinVideo(VideoPlayer vp)
    {
        StartCoroutine(SequenceEspaceEtFin());
    }

    private IEnumerator SequenceEspaceEtFin()
    {
        yield return new WaitForSeconds(delaiApresVideo);

        if (ecranVideo != null) ecranVideo.SetActive(false);
        if (environnementScene != null) environnementScene.SetActive(false);
        if (lumierePrincipale != null) lumierePrincipale.SetActive(false);

        RenderSettings.skybox = null;
        RenderSettings.ambientLight = Color.black;

        if (Camera.main != null)
        {
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = Color.black;
        }

        if (tunnelLumineuxEspace != null) tunnelLumineuxEspace.SetActive(true);
        if (texteFinCanvas != null) texteFinCanvas.SetActive(true);
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= SurFinVideo;
        }
    }
}
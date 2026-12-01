using UnityEngine;

public class PulseScale : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.05f;
    [SerializeField] private float vitesse = 3f;

    private Vector3 scaleDepart;

    private void Awake()
    {
        scaleDepart = transform.localScale;
    }

    private void Update()
    {
        float facteur = 1f + Mathf.Sin(Time.time * vitesse) * amplitude;
        transform.localScale = scaleDepart * facteur;
    }
}
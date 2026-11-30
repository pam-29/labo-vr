using UnityEngine;

public class FloatingObject : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.1f;
    [SerializeField] private float vitesse = 1f;
    [SerializeField] private float vitesseRotation = 20f;

    private Vector3 positionDepart;
    private float decalagePhase;

    private void Awake()
    {
        positionDepart = transform.localPosition;
        decalagePhase = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        float decalageY = Mathf.Sin(Time.time * vitesse + decalagePhase) * amplitude;
        transform.localPosition = positionDepart + new Vector3(0f, decalageY, 0f);

        transform.Rotate(Vector3.up, vitesseRotation * Time.deltaTime);
    }
}
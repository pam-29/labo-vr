using UnityEngine;

public class CowFlying: MonoBehaviour
{
    public float amplitudeHauteur = 0.5f;  
    public float vitesseFlottement = 1.2f; 

    public Vector3 vitesseRotation = new Vector3(5f, 15f, 3f);

    private Vector3 positionDepart;
    private float decalageAleatoire;

    void Start()
    {
        positionDepart = transform.position;
        decalageAleatoire = Random.Range(0f, 10f);

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
        }
    }

    void Update()
    {
        float nouveauY = positionDepart.y + Mathf.Sin((Time.time + decalageAleatoire) * vitesseFlottement) * amplitudeHauteur;
        transform.position = new Vector3(positionDepart.x, nouveauY, positionDepart.z);

        transform.Rotate(vitesseRotation * Time.deltaTime);
    }
}

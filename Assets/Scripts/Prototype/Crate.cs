using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]


public class Crate : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] private float lowestDrag;
    [SerializeField] private float highestDrag;
    private bool wind = false;
    private float x;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.drag = Random.Range(lowestDrag, highestDrag);

    }
    void Update()
    {
        if (transform.position.y < Camera.main.transform.position.y - 10)
        {
            Destroy(gameObject);
        }
        if (wind)
        {
            ApplyWind();
        }
    }

    public void ApplyWind()
    {
        Vector3 windDirection = new Vector3(x, 0, 0);
        float windForce = .2f;
        rb.AddForce(windDirection * windForce, ForceMode.Impulse);
    }
    public void SetWind(bool wind, float x)
    {
        this.wind = wind;
        this.x = x;
    }

    public void TurnOffRB()
    {
        rb.isKinematic = true;
        rb.detectCollisions = false;
    }
}

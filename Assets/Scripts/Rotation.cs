using UnityEngine;

public class rotation : MonoBehaviour
{
    public float rotationSpeed = 100f;
    private bool isRotating = false;

    void OnMouseDown()
    {
        Debug.Log("Object clicked : " + gameObject.name);
        isRotating = !isRotating;
        Debug.Log("Is Rotating : " + isRotating);
    }

    void Update()
    {
        if (isRotating)
        {
            Debug.Log("Updating rotation");
            transform.Rotate(rotationSpeed * Time.deltaTime*2, rotationSpeed * Time.deltaTime*4, rotationSpeed * Time.deltaTime*3);
        }
    }
}

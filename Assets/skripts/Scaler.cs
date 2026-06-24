using UnityEngine;

public class Scaler : MonoBehaviour
{
    public float scaleSpeed = 0.5f;

    private void Update()
    {
        transform.localScale += Vector3.one * scaleSpeed * Time.deltaTime;
    }
}
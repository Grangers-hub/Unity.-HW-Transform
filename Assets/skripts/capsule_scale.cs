using UnityEngine;

public class capsule_scale : MonoBehaviour
{
    public float scaleSpeed = 0.5f;

    void Update()
    {
        transform.localScale += Vector3.one * scaleSpeed * Time.deltaTime;
    }
}
using UnityEngine;

public class CloudMove : MonoBehaviour
{
    [SerializeField]
    private float _moveSpeed = 3f;
    private float _minX = -20f;

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * _moveSpeed * Time.deltaTime;
        if (transform.position.x <= _minX)
        {
            Destroy(gameObject);
        }
    }
    
}

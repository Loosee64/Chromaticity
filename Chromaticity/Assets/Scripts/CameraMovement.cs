using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] Transform positionReference;
    [SerializeField] Transform playerPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = positionReference.position;
        transform.rotation = positionReference.rotation;
        transform.LookAt(playerPos);
    }
}

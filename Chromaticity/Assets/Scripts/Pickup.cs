using UnityEngine;

public enum ColourType
{
    RED,
    GREEN,
    BLUE
}

public class Pickup : MonoBehaviour
{
    [SerializeField] Transform playerTransform;
    ColourType colourType;
    Rigidbody rb;
    Material material;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    private void OnEnable()
    {
        rb = GetComponent<Rigidbody>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        material = GetComponent<MeshRenderer>().material;

        int randType = Random.Range(0, 2);

        colourType = (ColourType)randType;
    }

    // Update is called once per frame
    void Update()
    {
        TrackPlayer();
    }

    public void Spawn(Vector3 position)
    {
        colourType = (ColourType)Random.Range(0, 2);

        switch(colourType)
        {
            case ColourType.RED:
                material.SetColor("_PrimaryColour", Color.red);
                break;
            case ColourType.GREEN:
                material.SetColor("_PrimaryColour", Color.green);
                break;
            case ColourType.BLUE:
                material.SetColor("_PrimaryColour", Color.blue);
                break;
        }

        transform.position = position;
    }

    void TrackPlayer()
    {
        Vector3 velocity = playerTransform.position - transform.position;

        rb.linearVelocity = velocity;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            ShopManager.IncreaseScrap(colourType);
            gameObject.SetActive(false);
        }
    }
}

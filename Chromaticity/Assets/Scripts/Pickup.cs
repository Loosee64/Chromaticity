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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    private void OnEnable()
    {
        rb = GetComponent<Rigidbody>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;

        int randType = Random.Range(0, 2);

        colourType = (ColourType)randType;
    }

    // Update is called once per frame
    void Update()
    {
        TrackPlayer();
    }

    public void Spawn(ColourType type, Vector3 position)
    {
        colourType = type;

        switch(colourType)
        {
            case ColourType.RED:
                break;
            case ColourType.GREEN:
                break;
            case ColourType.BLUE:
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

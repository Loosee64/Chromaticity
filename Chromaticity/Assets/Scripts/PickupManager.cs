using UnityEditor.Rendering;
using UnityEngine;

public class PickupManager : MonoBehaviour
{
    ObjectPool pickups;
    Health parentHealthRef;
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pickups = GetComponent<ObjectPool>();
        parentHealthRef = GetComponentInParent<Health>();
    }

    // Update is called once per frame
    void Update()
    {
        if (pickups.IsEmpty())
        {
            gameObject.SetActive(false);
        }

        if (!parentHealthRef.IsAlive())
        {
            for (int i = 0; i < pickups.poolSize; i++)
            {
                GameObject p = pickups.RequestObject();
                if (p.activeSelf == false)
                {
                    p.GetComponent<Pickup>().Spawn(transform.position);
                    p.gameObject.SetActive(true);
                }
            }
        }
    }
}

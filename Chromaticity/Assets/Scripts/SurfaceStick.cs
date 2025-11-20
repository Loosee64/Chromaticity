using UnityEngine;

public static class SurfaceStick
{
    public static void RotateToSurface(Transform transform, Vector3 hitNormal)
    {
        Quaternion rotation = Quaternion.FromToRotation(transform.up, hitNormal) * transform.rotation;
        transform.rotation = rotation;
    }

    public static void GetNormalAndPlace(Transform transform, out Vector3 hitNormal, float offset = 1)
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, -transform.up, out hit))
        {
            hitNormal = hit.normal;
            transform.position = hit.point + (hitNormal * offset);
        }
        else
        {
            hitNormal = Vector3.zero;
        }
    }

    public static void GetNormalAndPlaceInDirection(Transform transform, out Vector3 hitNormal, Transform direction, float offset = 1)
    {
        RaycastHit hit;

        Vector3 directionVec = transform.position - direction.position;

        if (Physics.Raycast(transform.position, directionVec, out hit))
        {
            hitNormal = hit.normal;
            transform.position = hit.point + (hitNormal * offset);
        }
        else
        {
            hitNormal = Vector3.zero;
        }
    }

    public static void PlaceOnSurface(Transform transform, float amountAboveSurface = 0f)
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, -transform.up, out hit))
        {
            transform.position = hit.point + hit.normal;
        }
    }

    public static Vector3 GetHitPoint(Transform transform)
    {
        RaycastHit hit;
        Physics.Raycast(transform.position, -transform.up, out hit);
        return hit.point;
    }
}

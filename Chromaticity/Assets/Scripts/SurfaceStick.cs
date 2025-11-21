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

    public static bool TryGetSurface(Vector3 origin, Vector3 dir, out RaycastHit hit, float distance = 2f)
    {
        return Physics.Raycast(origin, -dir, out hit, distance);
    }
}

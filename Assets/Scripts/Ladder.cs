
using UnityEngine;

public class Ladder : MonoBehaviour
{
    [Header("Settings")]
    public float climbSpeed = 3.0f;

    // Направление наружу от лестницы.
    // transform.forward должен смотреть от лестницы к игроку.
    public Transform facingDirection;

    public Vector3 GetFacingDirection()
    {
        Transform direction = facingDirection != null
            ? facingDirection
            : transform;

        return direction.forward;
    }
}

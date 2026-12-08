using UnityEngine;

/// Kills the player soon after they fall off the map, before the empty space under the level comes into view.
/// PlayerStats adds this automatically. Ordinary jumps and drops between ledges are left alone.
public class PlayerFallKill : MonoBehaviour
{
    [Tooltip("With no floor below, dying starts once the player is this far under where they last stood (metres).")]
    public float dropOverVoid = 1.5f;
    [Tooltip("How far down to look for floor before counting the fall as going off the map (metres).")]
    public float floorCheckDistance = 20f;
    [Tooltip("Dying always starts after falling this far under where they last stood, even with floor below (metres).")]
    public float maxFall = 12f;
    [Tooltip("Seconds in the air before either check counts, so teleports and scene loads never trigger it.")]
    public float minAirTime = 0.25f;

    PlayerStats stats;
    CharacterController controller;
    float lastGroundY, airTime;
    bool fresh;

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
        controller = GetComponent<CharacterController>();
    }

    void OnEnable()
    {
        fresh = true;
        airTime = 0f;
    }

    void Update()
    {
        if (!stats || stats.IsDead) return;

        if (fresh)
        {
            fresh = false;
            lastGroundY = transform.position.y;
        }

        if (!controller || controller.isGrounded)
        {
            lastGroundY = transform.position.y;
            airTime = 0f;
            return;
        }

        airTime += Time.deltaTime;
        if (airTime < minAirTime) return;

        float drop = lastGroundY - transform.position.y;
        if (drop >= maxFall || (drop >= dropOverVoid && !FloorBelow()))
            stats.Die();
    }

    bool FloorBelow()
    {
        foreach (RaycastHit h in Physics.RaycastAll(transform.position, Vector3.down, floorCheckDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            Collider c = h.collider;
            if (c.transform.IsChildOf(transform)) continue;
            if (c.GetComponentInParent<EnemyHitReaction>() || c.GetComponentInParent<AlienWildWest.PestChomper>()) continue;
            return true;
        }
        return false;
    }
}

using UnityEngine;
using UnityEngine.Events;

// A checkpoint across the channel. When the log passes through it, the game remembers this spot
// and the log restarts here after a fall.
//
// Setup: an empty object with a Box Collider (Is Trigger) that spans the whole channel.
// Its blue arrow (Z) must point the way the log travels.
// An optional child object called "SpawnPoint" decides exactly where the log appears.
[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    [Header("Order")]
    [Tooltip("-1 = use the order in the Hierarchy (the first checkpoint in the list is number 1). " +
             "Or type your own number.")]
    [SerializeField] int index = -1;

    [Header("Respawn")]
    [Tooltip("Where the log appears. Leave empty to use this object's position raised by Spawn Height.")]
    [SerializeField] Transform spawnPoint;
    [SerializeField] float spawnHeight = 1.5f;

    [Header("Look (optional)")]
    [Tooltip("A flag or banner that changes color when the checkpoint is reached.")]
    [SerializeField] Renderer flagRenderer;
    [SerializeField] Color inactiveColor = new Color(0.85f, 0.2f, 0.2f);
    [SerializeField] Color activeColor = new Color(0.2f, 0.9f, 0.3f);

    [Header("Events (sound, particles, UI)")]
    public UnityEvent onReached;

    bool reached;
    MaterialPropertyBlock block;

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
        SetFlagColor(inactiveColor);
    }

    void OnTriggerEnter(Collider other)
    {
        if (reached) return;

        LogBalance balance = other.GetComponentInParent<LogBalance>();
        if (balance == null) return;

        int myIndex = index >= 0 ? index : transform.GetSiblingIndex();
        Vector3 position = SpawnPosition;
        Vector3 direction = spawnPoint != null ? spawnPoint.forward : transform.forward;

        // Refused if this checkpoint (or a later one) was already reached, so you can't go backwards.
        if (!balance.TryActivateCheckpoint(myIndex, position, direction)) return;

        reached = true;
        SetFlagColor(activeColor);
        onReached.Invoke();
    }

    Vector3 SpawnPosition
    {
        get { return spawnPoint != null ? spawnPoint.position : transform.position + Vector3.up * spawnHeight; }
    }

    void SetFlagColor(Color color)
    {
        if (flagRenderer == null) return;
        if (block == null) block = new MaterialPropertyBlock();

        flagRenderer.GetPropertyBlock(block);
        block.SetColor("_BaseColor", color); // URP shaders
        block.SetColor("_Color", color);     // older shaders
        flagRenderer.SetPropertyBlock(block);
    }

    // Shows the trigger box and the direction the log will face when it restarts.
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.2f, 0.9f, 0.3f, 0.9f);

        BoxCollider box = GetComponent<BoxCollider>();
        if (box != null)
        {
            Matrix4x4 previous = Gizmos.matrix;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(box.center, box.size);
            Gizmos.matrix = previous;
        }

        Vector3 start = SpawnPosition;
        Vector3 direction = spawnPoint != null ? spawnPoint.forward : transform.forward;
        Gizmos.DrawWireSphere(start, 0.5f);
        Gizmos.DrawRay(start, direction.normalized * 4f);
    }
}
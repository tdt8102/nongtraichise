using UnityEngine;

public sealed class ValleyMap : MonoBehaviour
{
    [Header("Gameplay")]
    public Transform field;
    public Transform spawn;
    public Transform home;
    public Transform well;
    public Transform workbench;
    public Transform lantern;
    public Transform dock;
    public Transform pond;
    public Transform ruins;
    public Transform slimeSpawn;
    public Transform beetleSpawn;

    [Header("Camera and navigation")]
    public Transform cameraCenter;
    [Min(1f)] public float viewHeight = 11f;
    [Min(1f)] public float viewWidth = 18.2f;
    public BoxCollider2D walkableArea;
    public Collider2D[] blockers;
    public bool showDesignGuides = true;

    public bool CanWalk(Vector2 point)
    {
        if (!ContainsPoint(walkableArea, point)) return false;
        foreach (var blocker in blockers)
            if (blocker != null && blocker.enabled && blocker.gameObject.activeInHierarchy && ContainsPoint(blocker, point))
                return false;
        return true;
    }

    static bool ContainsPoint(Collider2D area, Vector2 point)
    {
        Vector2 local = area.transform.InverseTransformPoint(point);
        local -= area.offset;
        if (area is BoxCollider2D box)
            return Mathf.Abs(local.x) <= box.size.x * .5f && Mathf.Abs(local.y) <= box.size.y * .5f;
        return area is CircleCollider2D circle && local.sqrMagnitude <= circle.radius * circle.radius;
    }

    void OnDrawGizmos()
    {
        if (!showDesignGuides) return;
        if (field != null)
        {
            Gizmos.color = new Color(.96f, .83f, .38f);
            for (int row = 0; row < FarmGame.FieldRows; row++)
            for (int col = 0; col < FarmGame.FieldColumns; col++)
                Gizmos.DrawWireCube(field.position + new Vector3(col - FarmGame.FieldColumns / 2f + .5f,
                    row - FarmGame.FieldRows / 2f + .5f), new Vector3(.94f, .94f, 0));
        }
        DrawArea(walkableArea, Color.green);
        if (blockers == null) return;
        foreach (var blocker in blockers)
            DrawArea(blocker, new Color(1f, .4f, .27f));
    }

    static void DrawArea(Collider2D area, Color color)
    {
        if (area == null) return;
        Gizmos.color = color;
        Gizmos.matrix = area.transform.localToWorldMatrix;
        if (area is BoxCollider2D box) Gizmos.DrawWireCube(box.offset, box.size);
        if (area is CircleCollider2D circle) Gizmos.DrawWireSphere(circle.offset, circle.radius);
        Gizmos.matrix = Matrix4x4.identity;
    }
}

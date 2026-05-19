using UnityEngine;

public class GroundManger : MonoBehaviour
{
    [Header("移动区域边界（XZ 平面）")]
    public Vector2 minBounds = new Vector2(-50f, -50f);
    public Vector2 maxBounds = new Vector2(50f, 50f);
    [Header("怪物生成边界（XZ 平面）")]
    public Vector2 minBounds_en = new Vector2(-40f, -40f);
    public Vector2 maxBounds_en = new Vector2(40f, 40f);

    public float MinX => minBounds.x;
    public float MaxX => maxBounds.x;
    public float MinZ => minBounds.y;
    public float MaxZ => maxBounds.y;

    public float MinX_en => minBounds_en.x;
    public float MaxX_en => maxBounds_en.x;
    public float MinZ_en => minBounds_en.y;
    public float MaxZ_en => maxBounds_en.y;

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3((MinX + MaxX) * 0.5f, transform.position.y, (MinZ + MaxZ) * 0.5f);
        Vector3 size = new Vector3(MaxX - MinX, 0.1f, MaxZ - MinZ);
        Gizmos.DrawWireCube(center, size);

        Gizmos.color = Color.red;
        Vector3 center_en = new Vector3((MinX_en + MaxX_en) * 0.5f, transform.position.y, (MinZ_en + MaxZ_en) * 0.5f);
        Vector3 size_en = new Vector3(MaxX_en - MinX_en, 0.1f, MaxZ_en - MinZ_en);
        Gizmos.DrawWireCube(center_en, size_en);
    }
}
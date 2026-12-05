using UnityEngine;

// วางบน Empty GameObject ในซีน ที่จุดซึ่งผู้เล่นควรไปปรากฏ (ของ/ห้องนั้นๆ)
// ลาก SpawnId asset ใส่ช่อง Spawn Id Asset แล้วลาก asset ตัวเดียวกันใส่ใน EpisodeData / EpisodeStep
// ถ้าวางเป็นลูกของ BG ห้อง (ที่ BgSwitcher คุมอยู่) ระบบจะเปิดห้องนั้นให้อัตโนมัติ
public class SpawnPoint : MonoBehaviour
{
    [Tooltip("ลาก SpawnId asset ที่นี่ (Create → Coto → Spawn Id)")]
    public SpawnId spawnIdAsset;

    [Tooltip("แบบเก่า (พิมพ์ชื่อ) — ใช้เมื่อไม่ได้ใส่ Spawn Id Asset")]
    public string spawnId = "default_spawn";

    [Tooltip("ห้อง (BG root ที่ BgSwitcher คุม) ที่จุดนี้อยู่\nว่าง = หาจาก parent ให้เอง")]
    public GameObject room;

    [Header("Facing (optional)")]
    [Tooltip("ติ๊กเพื่อบังคับทิศที่ตัวละครหันเมื่อมาถึงจุดนี้")]
    public bool overrideFacing = false;
    public bool faceRight = true;

    // asset ตรงกัน = ใช่ / ถ้าไม่ได้ระบุ asset ให้เทียบด้วย string แบบเก่า
    public bool Matches(SpawnId asset, string legacyId)
    {
        if (asset != null) return spawnIdAsset == asset;
        return !string.IsNullOrEmpty(legacyId) && spawnId == legacyId;
    }

    private string Label => spawnIdAsset != null ? spawnIdAsset.name : spawnId;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 0.8f);

#if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 0.9f, Label);
#endif
    }
}
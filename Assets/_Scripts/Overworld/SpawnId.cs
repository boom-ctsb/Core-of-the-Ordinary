using UnityEngine;

/// <summary>
/// "ป้ายชื่อ" ของจุดเกิด — สร้างเป็นไฟล์ asset แล้วลากใส่ได้ทั้งที่ SpawnPoint (ในซีน)
/// และที่ EpisodeData / EpisodeStep (ไม่ต้องพิมพ์ชื่อ ไม่มีพิมพ์ผิด)
/// Create → Coto → Spawn Id
/// </summary>
[CreateAssetMenu(fileName = "Spawn_", menuName = "Coto/Spawn Id")]
public class SpawnId : ScriptableObject
{
    [TextArea]
    [Tooltip("โน้ตไว้ดูเอง เช่น 'ห้องนั่งเล่น ข้างโซฟา' (ไม่มีผลต่อเกม)")]
    public string note;
}
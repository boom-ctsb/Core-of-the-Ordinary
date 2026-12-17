using UnityEngine;

/// <summary>
/// สลับ "สถานะ" ของของ/ตัวละครตามขั้นของ EP เช่น ปกติ → พัง → หายไป → อยู่ที่อื่น
/// แต่ละสถานะคือ GameObject ราก 1 ตัว (วางตำแหน่ง/รูป/Interactable/Dialogue ของตัวเองได้)
/// ระบบเปิดแค่สถานะที่ตรงกับขั้นปัจจุบัน ที่เหลือปิด (ไม่มี Update)
/// วางสคริปต์นี้บน GameObject ที่เปิดอยู่ตลอด (parent ว่างๆ) แล้วใส่แต่ละสถานะเป็นลูก
/// </summary>
public class StepStateSwitcher : MonoBehaviour
{
    [System.Serializable]
    public class State
    {
        [Tooltip("ชื่อไว้ดูเอง เช่น 'ปกติ', 'พัง', 'ย้ายไปห้องใต้ดิน'  (ว่าง = ไม่แสดงอะไร เช่น 'หายไป' ให้เว้น Root ว่าง)")]
        public string stateName;

        [Tooltip("GameObject ของสถานะนี้ (เว้นว่างได้ = สถานะที่ของหายไปเลย)")]
        public GameObject root;

        [Tooltip("ขั้น (stepId) ที่ให้ใช้สถานะนี้ — ตรงกับ EpisodeStep.stepId")]
        public string[] activeInSteps;
    }

    [SerializeField] private State[] states = new State[0];

    [Tooltip("สถานะที่ใช้ตอน free time (ไม่มี EP รัน หรือ EP จบแล้ว)\n-1 = ใช้ Fallback")]
    [SerializeField] private int freeTimeStateIndex = 0;

    [Tooltip("สถานะที่ใช้เมื่อขั้นปัจจุบันไม่ตรงกับสถานะไหนเลย (เช่น ช่วง Intro)\n-1 = ปิดทุกสถานะ")]
    [SerializeField] private int fallbackStateIndex = 0;

    private void OnEnable()
    {
        EpisodeManager.OnStepChanged += Refresh;
        Refresh();
    }

    private void Start()
    {
        Refresh();
    }

    private void OnDisable()
    {
        EpisodeManager.OnStepChanged -= Refresh;
    }

    private void Refresh()
    {
        if (states == null) return;

        int active = ResolveActiveIndex();

        for (int i = 0; i < states.Length; i++)
        {
            GameObject root = states[i] != null ? states[i].root : null;
            if (root != null && root.activeSelf != (i == active))
                root.SetActive(i == active);
        }
    }

    private int ResolveActiveIndex()
    {
        EpisodeManager ep = EpisodeManager.Instance;
        bool storyRunning = ep != null && ep.CurrentPhase != EpisodeManager.EpisodePhase.Completed;

        if (!storyRunning) return ClampIndex(freeTimeStateIndex);

        for (int i = 0; i < states.Length; i++)
        {
            State s = states[i];
            if (s == null || s.activeInSteps == null) continue;
            for (int j = 0; j < s.activeInSteps.Length; j++)
                if (ep.IsInStep(s.activeInSteps[j])) return i;
        }
        return ClampIndex(fallbackStateIndex);
    }

    private int ClampIndex(int index) => index >= 0 && index < states.Length ? index : -1;
}
using UnityEngine;

/// <summary>
/// เปิด/ปิด GameObject ในฉากตามขั้นปัจจุบันของ EP
/// เช่น key object ที่ต้องโผล่หลังสู้จบ, ประตูห้องที่เปิดเมื่อถึงขั้นสืบหาสาเหตุ
/// วางสคริปต์นี้ไว้บน GameObject ที่ "เปิดอยู่ตลอด" (เช่น parent ว่างๆ) แล้วลาก object ที่จะซ่อน/แสดงใส่ targets
/// (ห้ามวางบน object ที่ถูกปิดเอง เพราะ object ปิดจะรับ event ไม่ได้)
/// แนะนำ: ให้ targets เป็น "กล่องแม่" ของ ObjectInteractable ไม่ใช่ตัว ObjectInteractable เอง
/// เพื่อไม่ให้ของที่เก็บไปแล้วถูกเปิดกลับมา
/// </summary>
public class StepActivator : MonoBehaviour
{
    public enum ActivationMode
    {
        ByStep,        // แสดงตาม stepId ที่ระบุ (แบบเดิม)
        FreeTimeOnly,  // แสดงเฉพาะตอน free time (ไม่มี EP รัน หรือ EP จบแล้ว)
        StoryOnly      // แสดงเฉพาะตอน EP รันอยู่ (ทุกขั้น)
    }

    [Tooltip("ByStep = ตาม stepId ด้านล่าง\nFreeTimeOnly = เห็นเฉพาะตอนเดินเล่นปกติ (ตัวละครทำอาหาร/ล้างจาน)\nStoryOnly = เห็นเฉพาะตอนเล่นเนื้อเรื่อง")]
    [SerializeField] private ActivationMode mode = ActivationMode.ByStep;

    [Tooltip("stepId ที่ต้องการให้ targets แสดง (ตรงกับ EpisodeStep.stepId) — ใช้เมื่อ Mode = ByStep")]
    [SerializeField] private string[] activeInSteps;

    [Tooltip("true = แสดงเมื่ออยู่ในขั้นที่ระบุ ซ่อนเมื่อไม่ใช่\nfalse = กลับกัน (ซ่อนเมื่ออยู่ในขั้นที่ระบุ)")]
    [SerializeField] private bool showInListedSteps = true;

    [Tooltip("เมื่อ EP ไม่ได้รันอยู่ (ไม่มี EpisodeManager) ให้แสดงไหม — ไว้เทสฉากเดี่ยว")]
    [SerializeField] private bool visibleWithoutEpisode = true;

    [SerializeField] private GameObject[] targets;

    private void OnEnable()
    {
        EpisodeManager.OnStepChanged += Refresh;
        Refresh();
    }

    private void Start()
    {
        // EpisodeManager.Instance พร้อมแล้วหลังทุก Awake
        Refresh();
    }

    private void OnDisable()
    {
        EpisodeManager.OnStepChanged -= Refresh;
    }

    private void Refresh()
    {
        bool visible;
        EpisodeManager ep = EpisodeManager.Instance;

        bool storyRunning = ep != null && ep.CurrentPhase != EpisodeManager.EpisodePhase.Completed;

        if (mode == ActivationMode.FreeTimeOnly)
        {
            visible = !storyRunning;
        }
        else if (mode == ActivationMode.StoryOnly)
        {
            visible = storyRunning;
        }
        else if (ep == null)
        {
            visible = visibleWithoutEpisode;
        }
        else
        {
            bool inListed = false;
            if (activeInSteps != null)
            {
                for (int i = 0; i < activeInSteps.Length; i++)
                {
                    if (ep.IsInStep(activeInSteps[i])) { inListed = true; break; }
                }
            }
            visible = showInListedSteps ? inListed : !inListed;
        }

        if (targets == null) return;
        for (int i = 0; i < targets.Length; i++)
            if (targets[i] != null && targets[i].activeSelf != visible)
                targets[i].SetActive(visible);
    }
}
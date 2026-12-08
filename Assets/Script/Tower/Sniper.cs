using UnityEngine;
using UnityEngine.EventSystems;

public class Sniper : Tower
{
    [Header("Tấn công")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float attackSpeed = 3f;   

    [Header("Điều khiển")]
    [SerializeField] private bool allowHold = false;   // true: giữ chuột/Space để bắn liên tục

    [Header("Âm thanh")]
    [SerializeField] private AudioClip shootSound;
    [SerializeField, Range(0f, 1f)] private float shootVolume = 1f;

    private float nextAttack;

    protected override float RangeToShow => 0f;

    protected override void Tick()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;
        if (Time.timeScale == 0f) return;                       
        if (BuildManager.Instance != null && BuildManager.Instance.isBuilding) return;  
        if (SpellManager.Instance != null && SpellManager.Instance.IsTargeting) return;

        bool mouseDown = allowHold ? Input.GetMouseButton(0) : Input.GetMouseButtonDown(0);
        bool spaceDown = allowHold ? Input.GetKey(KeyCode.Space) : Input.GetKeyDown(KeyCode.Space);

        // click lên UI (nút tower, setting...) thì không tính là bắn
        if (mouseDown && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            mouseDown = false;

        if (!mouseDown && !spaceDown) return;
        if (Time.time < nextAttack) return;

        Shoot();
    }

    void Shoot()
    {
        // vị trí chuột tại thời điểm bấm, đổi sang tọa độ thế giới
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouse.z = 0f;

        Vector2 dir = mouse - transform.position;
        if (dir.sqrMagnitude < 0.0001f) return;   // chuột trùng tâm tower thì bỏ qua

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Quaternion rot = Quaternion.Euler(0f, 0f, angle);

        transform.rotation = rot;   
        Instantiate(bulletPrefab, firePoint.position, rot);

        if (shootSound != null)
            AudioSource.PlayClipAtPoint(shootSound, transform.position, shootVolume * GameAudio.SfxVolume);

        nextAttack = Time.time + 1f / attackSpeed;
    }
}
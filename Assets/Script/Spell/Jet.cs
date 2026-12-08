using UnityEngine;
using FMODUnity;
using FMOD.Studio;
public class Jet : MonoBehaviour
{
    [SerializeField] private float speed = 6.5f;
    [SerializeField] private float dropLead = 3f;     
    [SerializeField] private float dropSpacing = 1f; 

    private Vector2 target;
    private SpellData spell;
    private int dropped;
    private EventInstance flybyInstance;

    public void Init(Vector2 targetPoint, SpellData data)
    {
        if (!data.JetPass.IsNull)
        {
            flybyInstance = RuntimeManager.CreateInstance(data.JetPass);
            RuntimeManager.AttachInstanceToGameObject(flybyInstance, gameObject);   
            flybyInstance.start();
        }
        if (!data.JetPass.IsNull) FMODUnity.RuntimeManager.PlayOneShot(data.JetPass, transform.position);
        target = targetPoint;
        spell = data;
    }
    void Update()
    {
        if (spell == null) return;

        transform.position += Vector3.down * speed * Time.deltaTime;

        if (dropped < spell.rocketCount &&
            transform.position.y <= target.y + dropLead - dropped * dropSpacing)
            Drop();

        Camera cam = Camera.main;
        if (transform.position.y < cam.transform.position.y - cam.orthographicSize - 3f)
            Destroy(gameObject);  
    }
    void Drop()
    {
        dropped++;
        GameObject r = Instantiate(spell.rocketPrefab, transform.position, Quaternion.identity);
        Vector2 landing = target + Random.insideUnitCircle * spell.landingSpread;
        r.GetComponent<Rocket>().Init(landing, spell.radius, spell.damage);
    }
    void OnDestroy()
    {
        if (!flybyInstance.isValid()) return;
        flybyInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        flybyInstance.release();
    }
}
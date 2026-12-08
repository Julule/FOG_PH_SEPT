using UnityEngine;

public class CharacterOrientation : MonoBehaviour
{
    public Transform player;
    [Range(0f, 1f)]
    public float influence = 0.3f; // 0 = pas de rotation, 1 = lookAt complet
    [SerializeField] float maxAngle = 20f;
    Quaternion startRot;

    void Start()
    {
        startRot = transform.rotation;
    }

    void LateUpdate()
    {
        Debug.DrawRay(transform.position, transform.forward * 10f, Color.red);
        Debug.DrawRay(transform.position, transform.right * 2f, Color.blue);
        Debug.DrawRay(transform.position, transform.up * 2f, Color.green); 
    Vector3 dir = player.position - transform.position;

    // on ignore la hauteur
    dir.y = 0f;

    Quaternion targetRot = Quaternion.LookRotation(dir);

    transform.rotation = Quaternion.Euler(
        0f,
        targetRot.eulerAngles.y,
        0f
    );
    }
}

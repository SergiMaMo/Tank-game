using Photon.Pun;
using UnityEngine;
using UnityEngine.InputSystem;

public class TankController : MonoBehaviour, IHitable
{
    private InputActions controls;
    private Vector2 moveInput;
    [SerializeField] public float Velocity;
    private PhotonView photonView;
    private Rigidbody2D rb;
    public GameObject projectilePrefab;
    public Transform firePoint;
    private Vector2 move;
    Vector2 direction;
    public bool isHit  = false;
    void Awake()
    {
        controls = new InputActions();
        rb = GetComponent<Rigidbody2D>();
        photonView = GetComponent<PhotonView>();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        var objectHitted = collision.gameObject.GetComponent<ICollectable>();

        if (objectHitted != null)
        {
            objectHitted.OnCollect(this);
        }
    }
    void OnEnable()
    {
        if (photonView.IsMine)
        {
            controls.Enable();
            controls.Tank.Fire.performed += OnFire;
        }
    }
    void OnDisable() => controls.Disable();

    void FixedUpdate()
    {
        if (!photonView.IsMine) return;
        move = controls.Tank.Move.ReadValue<Vector2>();
        // Movimiento
        rb.velocity = move.normalized * Velocity;

        if (Mathf.Abs(controls.Tank.Move.ReadValue<Vector2>().x) > 0.1 || Mathf.Abs(controls.Tank.Move.ReadValue<Vector2>().y) > 0.1)
        {
            direction = controls.Tank.Move.ReadValue<Vector2>();
        }

        if (isHit)
        {
            PhotonNetwork.Destroy(gameObject);
            PhotonNetwork.LoadLevel(0);
        }

        // Rotación
        if (move != Vector2.zero)
        {
            float angle = Mathf.Atan2(move.x, move.y) * Mathf.Rad2Deg;
            rb.rotation = -angle;
        }
    }
    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Shoot();
        }
    }
    void Shoot()
    {
        
        GameObject bullet = PhotonNetwork.Instantiate("Proyectile", firePoint.position, Quaternion.identity);

        
        bullet.GetComponent<ProyectileController>().SetDirection(direction);
    }

    public void OnHIt(TankController tank) {

        isHit = true;
    }

}
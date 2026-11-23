using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private int WeaponDamage = 25; 
    [Header("Camera")] [SerializeField] private Camera cam;
    [Header("Movement")]
    [SerializeField] private float camSensitivity;
    [SerializeField] private float moveSensitivity;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float range = 3;

    [Header("Inputs")]
    [SerializeField] private InputActionReference zqsd;
    [SerializeField] private InputActionReference mouseMovement;
    [SerializeField] private InputActionReference ability;
    [SerializeField] private InputActionReference fire;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private float jumpHeight = 1.2f;
    
    [Header("GroundCheck")]
    [SerializeField] private float groundCheckDistance;
    [SerializeField] private LayerMask groundCheckMask;

    private CharacterController controller;
    private float rotationX = 0.0f;
    private bool isGrounded = false;
    private Vector3 velocity = Vector3.zero;
   
   public void AddDamage(float percent)
    {
        WeaponDamage = Mathf.RoundToInt(WeaponDamage * (1.0f+percent/100f));
    }

    public void AddSpeed(float percent)
    {
        moveSensitivity = moveSensitivity * (1.0f+percent/100f);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (zqsd)
        {
            zqsd.action.Enable();
        }

        if (mouseMovement)
        {
            mouseMovement.action.Enable();
        }

        if (jump)
        {
            jump.action.Enable();
        }

        if (fire)
        {
            fire.action.performed += FirePressed;
            fire.action.Enable();
        }
                if (ability)
        {
            ability.action.performed += AbilityPressed;
            ability.action.Enable();
        }

        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnDisable()
    {
        // chaque += doit avoir son -= : sinon le tir reste abonné plusieurs fois
        if (fire)
        {
            fire.action.performed -= FirePressed;
        }
        if (ability)
        {
            ability.action.performed -= AbilityPressed;
        }
    }

    // point de départ visuel des traînées de tir (un peu en bas à droite de la caméra)
    private Vector3 MuzzlePosition()
    {
        return cam.transform.position + cam.transform.right * 0.25f - cam.transform.up * 0.2f + cam.transform.forward * 0.3f;
    }

        private void AbilityPressed(InputAction.CallbackContext obj)
    {
        RaycastHit hit;
        Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width / 2.0f, Screen.height / 2.0f, 0));

        Color abilityColor = new Color(0.3f, 0.7f, 1f);
        Vector3 end = ray.origin + ray.direction * (range / 2);
        if (Physics.Raycast(ray, out hit,range/2))
        {
            end = hit.point;
            HitEffects.Burst(hit.point, hit.normal, abilityColor, 20, 3f, 0.1f);
            Transform objectHit = hit.transform;
            EnemyController enemy = objectHit.GetComponentInParent<EnemyController>();
            if (enemy != null)
            {
                enemy.Immobilize();
            }
        }
        HitEffects.Tracer(MuzzlePosition(), end, abilityColor, 0.12f);
    }

    private void FirePressed(InputAction.CallbackContext obj)
    {
        RaycastHit hit;
        Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width / 2.0f, Screen.height / 2.0f, 0));

        Color shotColor = new Color(1f, 0.85f, 0.3f);
        Vector3 end = ray.origin + ray.direction * range;
        if (Physics.Raycast(ray, out hit,range))
        {
            end = hit.point;
            HitEffects.Burst(hit.point, hit.normal, shotColor);
            Transform objectHit = hit.collider.transform;
            Health enemy = objectHit.GetComponentInParent<Health>();
            Hitbox hitbox= objectHit.GetComponent<Hitbox>();
            float multiplier = 1;
            if(hitbox !=null){
                multiplier=hitbox.GetMultiplier();
            }
            if (enemy != null)
            {
                int damage = Mathf.RoundToInt(WeaponDamage*multiplier);
                Debug.Log(multiplier);
                enemy.TakeDamage(damage);
            }
        }
        HitEffects.Tracer(MuzzlePosition(), end, shotColor);
    }

    // Update is called once per frame
    void Update()
    {
        
        isGrounded =  controller.isGrounded;
        if(jump.action.WasPressedThisFrame() && isGrounded){velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);}
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        float mouseX = mouseMovement.action.ReadValue<Vector2>().x * camSensitivity * Time.deltaTime;
        float mouseY = mouseMovement.action.ReadValue<Vector2>().y * camSensitivity * Time.deltaTime;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);
        cam.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.Rotate(Vector3.up * mouseX);
        
        Vector2 zqsdValue = zqsd.action.ReadValue<Vector2>();
        controller.Move(transform.TransformDirection(new Vector3(zqsdValue.x, 0, zqsdValue.y)).normalized * moveSensitivity * Time.deltaTime);
        
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
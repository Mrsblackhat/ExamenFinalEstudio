using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class EstudioMovimiento : MonoBehaviour
{
    [SerializeField] InputActionReference moveInput;
    [SerializeField] float speed = 5.0f;
    [SerializeField] Transform cameraTransform;

    [SerializeField] InputActionReference attackInput;
    [SerializeField] GameObject attackPoint;
    public float attackTimer = 1;

    CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    Vector3 MoveDir;
    private void Update()
    {
        Move();
        RotateToForward();
    }

    private void OnEnable()
    {
        moveInput.action.Enable();

        moveInput.action.started += OnMove;
        moveInput.action.performed += OnMove;
        moveInput.action.canceled += OnMove;

        attackInput.action.Enable();

        attackInput.action.started += OnAttack;
        attackInput.action.canceled += OnAttack;
    }

    private void OnDisable()
    {
        moveInput.action.Disable();

        moveInput.action.started -= OnMove;
        moveInput.action.performed -= OnMove;
        moveInput.action.canceled -= OnMove;

        attackInput.action.Disable();

        attackInput.action.started -= OnAttack;
        attackInput.action.canceled -= OnAttack;
    }

    Vector3 moveInputDirection;
    private void OnMove(InputAction.CallbackContext ctx)
    {
        moveInputDirection = new Vector3(ctx.ReadValue<Vector2>().x, 0, ctx.ReadValue<Vector2>().y);
    }

    private void OnAttack(InputAction.CallbackContext ctx)
    {
        StartCoroutine(Attack());
    }

    IEnumerator Attack()
    {
        attackPoint.SetActive(true);

        yield return new WaitForSeconds(1);

        attackPoint.SetActive(false);
    }

    private void Move()
    {
        MoveDir = (moveInputDirection.x * cameraTransform.right + moveInputDirection.z * cameraTransform.forward).normalized; ;
        MoveDir.y = 0;

        controller.Move(MoveDir * speed * Time.deltaTime);
    }

    private void RotateToForward()
    {
        Vector3 cameraFwd = cameraTransform.forward;
        cameraFwd.y = 0;

        if (cameraFwd.sqrMagnitude > 0)
        {
            transform.rotation = Quaternion.LookRotation(cameraFwd);
        }
    }

    public float maxHP = 100;
    public float currentHP = 100;
    public float healingfactor = 10;

    public void Heal()
    {
        if (currentHP > 0)
        {
            currentHP += healingfactor;
            currentHP = Mathf.Clamp(currentHP, 0, maxHP);
            Debug.Log("Me he curado");
        }
    }

    public float damagefactor = 10;
    public void TakeDamage()
    {
        currentHP -= damagefactor;
        Debug.Log("Me han reventado");
        if (currentHP <= 0)
        {
            Debug.Log("He perdido");
        }
    }
}

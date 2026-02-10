using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Camera_Follow : MonoBehaviour
{
    public Transform player;
    public float mouseSense = 2f;
    public float minY = -35f;
    public float maxY = 60f;

    float xRotation;
    float yRotation;

    public float rotationSmoothTime = 0.08f;
    public float followSmoothTime = 0.1f;
    public Vector3 followOffset = new Vector3(0f, 1.6f, -3f);

    float currentX;
    float currentY;
    float xVelocity;
    float yVelocity;

    Vector3 followVelocity;

    [Header("Lock On")]
    public bool isLockedOn;
    public Transform lockTarget;
    public EnemyHealth targetHealth;
    public float lockOnRange = 15f;
    public float lockRotationSpeed = 8f;
    public Image enemyHpBarBorder;
    public Image enemyHpBar;
    

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse2))
        {
            if (isLockedOn)
            {
                ClearLock();
            }
            else
            {
                FindLockTarget();
            }
        }

        if (targetHealth != null && targetHealth.dying)
        {
            ClearLock();
        }

        SyncLockState();
        UpdateEnemyHpUI();
    }

    void SyncLockState()
    {
        var playerMove = player.GetComponent<Player_Movement>();
        playerMove.isLockedOn = isLockedOn;
        playerMove.lockTarget = lockTarget;
    }

    void ClearLock()
    {
        enemyHpBar.enabled = false;
        isLockedOn = false;
        targetHealth = null;
        lockTarget = null;
    }

    private void LateUpdate()
    {
        if (isLockedOn && lockTarget != null)
        {
            Vector3 dir = lockTarget.position - player.position;
            dir.y = 0f;

            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, lockRotationSpeed * Time.deltaTime);
        }
        else
        {
            HandleRotation();
        }
        HandleFollow();
    }



    void HandleRotation()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSense * 100f * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSense * 100f * Time.deltaTime;

        xRotation -= mouseY;
        yRotation += mouseX;
        xRotation = Mathf.Clamp(xRotation, minY, maxY);

        currentX = Mathf.SmoothDamp(currentX, xRotation, ref xVelocity, rotationSmoothTime);
        currentY = Mathf.SmoothDamp(currentY, yRotation, ref yVelocity, rotationSmoothTime);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }

    void HandleFollow()
    {
        Vector3 targetPos = player.position + transform.rotation * followOffset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref followVelocity, followSmoothTime);
    }

    void FindLockTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        float closestDistance = Mathf.Infinity;
        Transform closestEnemy = null;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(player.position, enemy.transform.position);
            if (distance < lockOnRange && distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy.transform;
            }
        }

        lockTarget = closestEnemy;

        if (lockTarget != null)
        {
            targetHealth = lockTarget.GetComponent<EnemyHealth>();
        }
        else
        {
            targetHealth = null;
        }

        isLockedOn = lockTarget != null;
    }

    void UpdateEnemyHpUI()
    {
        if (!isLockedOn || targetHealth == null)
        {
            enemyHpBarBorder.enabled = false;
            enemyHpBar.enabled = false;
            return;
        }
        enemyHpBarBorder.enabled = true;
        enemyHpBar.enabled = true;
        enemyHpBar.fillAmount = targetHealth.HealthPercent;
    }

}

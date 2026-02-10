using UnityEngine;

public class LockOnTarget : MonoBehaviour
{
    public GameObject lockOnUI;
    EnemyHealth health;

    void Awake()
    {
        lockOnUI.SetActive(false);
        health = GetComponent<EnemyHealth>();
    }
    void Update()
    {
        if (health.dying)
            SetLocked(false);
    }
    void LateUpdate()
    {
        if (lockOnUI.activeSelf)
        {
            lockOnUI.transform.LookAt(
                Camera.main.transform.position,
                Vector3.up
            );
        }
    }

    public void SetLocked(bool value)
    {
        lockOnUI.SetActive(value);
    }
}

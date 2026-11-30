using UnityEngine;

public class GlowManager : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 90f;   // độ/giây, luôn nhập số dương
    [SerializeField] private bool resetOnEnable = true;   // reset góc xoay mỗi lần bật

    private Quaternion initialRotation;

    void Awake()
    {
        initialRotation = transform.localRotation;
    }

    void OnEnable()
    {
        if (resetOnEnable)
            transform.localRotation = initialRotation;
    }

    void Update()
    {
        // Trục Z, dấu trừ = theo chiều kim đồng hồ
        transform.Rotate(0f, 0f, -rotationSpeed * Time.unscaledDeltaTime, Space.Self);
    }
}
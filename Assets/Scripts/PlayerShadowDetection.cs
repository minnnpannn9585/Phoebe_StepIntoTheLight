using UnityEngine;

[DisallowMultipleComponent]
public class PlayerShadowDetection : MonoBehaviour
{
    public Color normalColor = Color.green;
    public Color shadowColor = Color.red;

    private Renderer playerRenderer;
    private bool _failed;

    private void Start()
    {
        playerRenderer = GetComponent<Renderer>();
        SetNormal();
    }

    private void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(h, 0, v) * 5f * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryFailByShadow(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        TryFailByShadow(collision.collider);
    }

    private void OnCollisionStay(Collision collision)
    {
        // 防止高速情况下漏掉 Enter；同时避免只碰到一帧的偶发现象
        TryFailByShadow(collision.collider);
    }

    private void OnTriggerExit(Collider other)
    {
        if (_failed)
            return;

        if (other.CompareTag("Shadow"))
            SetNormal();
    }

    private void TryFailByShadow(Collider other)
    {
        if (_failed)
            return;

        if (!other.CompareTag("Shadow"))
            return;

        _failed = true;
        if (playerRenderer != null)
            playerRenderer.material.color = shadowColor;

        Debug.Log("Hit shadow! Game Over.");
        // TODO: 在这里接入你的失败逻辑（重开/扣血/禁用移动等）
    }

    private void SetNormal()
    {
        if (playerRenderer != null)
            playerRenderer.material.color = normalColor;
    }
}
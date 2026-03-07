using UnityEngine;

/// <summary>
/// Sistema de câmera que segue o jogador com suavização
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothDamp = 0.3f;
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10f);
    [SerializeField] private bool useConfiner = false;
    [SerializeField] private Vector4 cameraBounds = Vector4.zero; // x, y, width, height
    [SerializeField] private float zOffset = -10f;

    private Vector3 velocity = Vector3.zero;
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = GetComponent<Camera>();
        if (target == null)
        {
            target = GameObject.FindGameObjectWithTag(Constants.PLAYER_TAG)?.transform;
        }
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 targetPosition = target.position + offset;
        targetPosition.z = zOffset;

        if (useConfiner && mainCamera != null)
        {
            targetPosition = ConfineCamera(targetPosition);
        }

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothDamp
        );
    }

    /// <summary>
    /// Confina a câmera dentro dos limites especificados
    /// </summary>
    private Vector3 ConfineCamera(Vector3 targetPos)
    {
        float halfWidth = mainCamera.orthographicSize * mainCamera.aspect;
        float halfHeight = mainCamera.orthographicSize;

        float minX = cameraBounds.x + halfWidth;
        float maxX = cameraBounds.x + cameraBounds.z - halfWidth;
        float minY = cameraBounds.y + halfHeight;
        float maxY = cameraBounds.y + cameraBounds.w - halfHeight;

        targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
        targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);

        return targetPos;
    }

    /// <summary>
    /// Define o alvo que a câmera deve seguir
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    /// <summary>
    /// Define os limites da câmera
    /// </summary>
    public void SetBounds(Vector4 bounds)
    {
        cameraBounds = bounds;
        useConfiner = true;
    }
}

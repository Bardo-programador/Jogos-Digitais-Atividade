using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;   // jogador
    [SerializeField] private float smoothSpeed = 5f;

    void LateUpdate()
    {
        if (target == null) return;
        
        // Posição desejada (mantém Z da câmera)
        Vector3 desiredPosition = new Vector3(target.position.x, target.position.y, transform.position.z);

        // Interpola suavemente para evitar "sacudidas"
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // Não altera a rotação da câmera
        transform.rotation = Quaternion.identity;
    }


    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public void SetSize(float size)
    {
        Camera cam = GetComponent<Camera>();
        if (cam) cam.orthographicSize = size;
    }
}
using UnityEngine;

public class NavigasiKamera : MonoBehaviour
{
    public float kecepatanGerak = 6f;
    public float kecepatanPutar = 2.5f;

    private float rotasiX = 0f;
    private float rotasiY = 0f;

    void Start()
    {
        Vector3 sudutAwal = transform.eulerAngles;
        rotasiY = sudutAwal.x;
        rotasiX = sudutAwal.y;
    }

    void Update()
    {
        float gerakZ = 0f;
        float gerakX = 0f;
        float gerakY = 0f;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) gerakZ += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) gerakZ -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) gerakX += 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) gerakX -= 1f;

        if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Space)) gerakY += 1f;
        if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.LeftShift)) gerakY -= 1f;

        Vector3 arah = (transform.forward * gerakZ + transform.right * gerakX + Vector3.up * gerakY).normalized;
        transform.position += arah * kecepatanGerak * Time.deltaTime;

        if (Input.GetMouseButton(0) || Input.GetMouseButton(1))
        {
            rotasiX += Input.GetAxis("Mouse X") * kecepatanPutar;
            rotasiY -= Input.GetAxis("Mouse Y") * kecepatanPutar;
            rotasiY = Mathf.Clamp(rotasiY, -85f, 85f);
            transform.rotation = Quaternion.Euler(rotasiY, rotasiX, 0f);
        }
    }
}
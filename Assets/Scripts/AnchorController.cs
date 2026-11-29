using UnityEngine;

public class AnchorController : MonoBehaviour
{
    public float speed = 3.0f;

    void Update()
    {
        Vector3 move = Vector3.zero;
        if (Input.GetKey(KeyCode.UpArrow))    move.z += speed * Time.deltaTime;
        if (Input.GetKey(KeyCode.DownArrow))  move.z -= speed * Time.deltaTime;
        if (Input.GetKey(KeyCode.LeftArrow))  move.x -= speed * Time.deltaTime;
        if (Input.GetKey(KeyCode.RightArrow)) move.x += speed * Time.deltaTime;
        if (Input.GetKey(KeyCode.Home))       move.y += speed * Time.deltaTime;
        if (Input.GetKey(KeyCode.End))        move.y -= speed * Time.deltaTime;
        transform.position += move;
    }
}
using UnityEngine;

public class Player : MonoBehaviour
{

    public Rigidbody player;
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Move () {
        
        player.linearVelocity = transform.forward * 5 * Input.GetAxis("Vertical") +
                        transform.right  ;

        float mouse_x = Input.GetAxis("Mouse X");
        player.transform.Rotate(0,mouse_x,0);
        float mouse_y = Input.GetAxis("Mouse Y");
        Vector3 rot = Camera.main.transform.localEulerAngles;
        if(rot.x + mouse_y < 60 || rot.x + mouse_y > 300)
        {
            rot.x = rot.x - mouse_y;
        }
        Camera.main.transform.localEulerAngles = rot;
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }
}

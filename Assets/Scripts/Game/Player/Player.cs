using UnityEngine;

public class Player : MonoBehaviour
{
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    void Move()
    {
        float speed = GeneralValue.noteInterval;
        Rigidbody2D rd = this.GetComponent<Rigidbody2D>();
        if (Input.GetKey(KeyCode.UpArrow))
        {
            rd.MovePosition(new Vector2(transform.position.x, transform.position.y + speed));
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            rd.MovePosition(new Vector2(transform.position.x, transform.position.y - speed));
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            rd.MovePosition(new Vector2(transform.position.x + speed, transform.position.y));
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            rd.MovePosition(new Vector2(transform.position.x - speed, transform.position.y));
        }
    }
}

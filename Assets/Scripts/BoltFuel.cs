using Unity.VisualScripting;
using UnityEngine;

public class BoltFuel : MonoBehaviour
{   // assigning variable; keybinds, asteroid movement and rotation speed.
    [SerializeField] public float normalSpeed = 2.0f;
    [SerializeField] public float boostSpeed = 2.5f;
    public float accelerate = 5f;
    public float decelerate = 4f;
    public Rigidbody2D myRigid;
    private float currentSpeed;

    void Start()
    {
        myRigid = this.GetComponent<Rigidbody2D>();
        currentSpeed = normalSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        //spaceship collision
        if (collision.gameObject.name == "Spaceship") //when colliding with spaceship
        {
            collision.gameObject.GetComponent<SpaceshipScript>().RefillFuel();

            Destroy(gameObject);
        }
    }


    private void Update() //visual acceleration and deceleration
        {
            bool isBoosting = SpaceshipScript.IsBoosting;
            float targetSpeed = isBoosting ? boostSpeed : normalSpeed;
            float speedChange = isBoosting ? accelerate : decelerate;

            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, speedChange * Time.deltaTime);

            this.transform.Translate(Vector3.down * currentSpeed * Time.deltaTime, Space.World); //asteroid downwards motion

        }

    }


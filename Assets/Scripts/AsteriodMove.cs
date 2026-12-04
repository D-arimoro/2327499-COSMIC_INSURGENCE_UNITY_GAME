using Unity.VisualScripting;
using UnityEngine;

public class AsteroidMove : MonoBehaviour
{   // assigning variable; keybinds, asteroid movement and rotation speed.
    private float normalSpeed = 4.0f;
    private float boostSpeed = 8.0f;
    public float accelerate = 5f;
    public float decelerate = 2f;
    [SerializeField] public float rotationSpeed = 0.5f;
    //public KeyCode boostKey = KeyCode.LeftShift;
    public Rigidbody2D myRigid;
    private float currentSpeed;
    private ParticleSystem myPart;

    void Start()
    {
        myRigid = this.GetComponent<Rigidbody2D>();
        myPart = GetComponent<ParticleSystem>();
        currentSpeed = normalSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision) //particle system for asteroid explosion
    {
        if (myPart != null)
        {
            myPart.Play();
        }

        HealthBarScript health = collision.gameObject.GetComponentInParent<HealthBarScript>();
        if (health != null)
        {
            health.TakeDamage();
        }
        //spaceship collision
        if (collision.gameObject.name == "Spaceship") //when colliding with spaceship
        {
            screenShake shake = Camera.main.GetComponent<screenShake>();
            if (shake != null)
            {
                shake.StartCoroutine(shake.Shaking());  //shakes screen on collisoin
            }

            Destroy(gameObject, 0.2f);  //Destroys collided asteroid in 0.2seconds
        }



        //Asteroid collisions
        if (collision.gameObject.CompareTag("Asteroid"))  //Added "Asteroid" tag to asteroid prefabs in inspector
        {
            Destroy(gameObject, 0.2f);    //Destroys collided asteroid in 0.2seconds

        }
    }

        private void OnCollisionExit2D(Collision2D collision) //particle system for asteroid explosions
        {
         if (myPart != null)
             {
            myPart.Stop();
            }

    }
        void Update() //visual acceleration and deceleration
    {
        bool isBoosting = SpaceshipScript.IsBoosting;
        float targetSpeed = isBoosting ? boostSpeed : normalSpeed;
        float speedChange = isBoosting ? accelerate : decelerate;

        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, speedChange * Time.deltaTime);

        this.transform.Translate(Vector3.down * currentSpeed * Time.deltaTime, Space.World); //asteroid downwards motion
        this.transform.Rotate(new Vector3(0, 0, rotationSpeed)); //asteroid spinning on its axis
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



public class SpaceshipScript : MonoBehaviour
{
    public KeyCode left;
    public KeyCode right;
    private KeyCode boost = KeyCode.LeftShift;
    public float moveSpeed = 5f;
    //public float rotationSpeed = 10f;
    public ParticleSystem myPart;
    public Rigidbody2D myRigid;
    private float movementX = 0f;
    [SerializeField] private Image FuelBar;
    [SerializeField, Min(0.1f)] private float FuelCap = 3.5f; // max fuel duration
    private float CurrentFuel;
    public static bool IsBoosting {get; private set;}
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myPart = GameObject.Find("EngineBoost").GetComponent<ParticleSystem>();
        myRigid = this.GetComponent<Rigidbody2D>();
        CurrentFuel = FuelCap;
        FuelBar.fillAmount = 1f;

    }

    // Update is called once per frame
    void Update() // left and right motion for spaceship
    {
        movementX = 0f;

        if (Input.GetKey(left))
        {
            movementX = -1f;
        }

        if (Input.GetKey(right))
        {
            movementX = 1f;
        }

        IsBoosting = Input.GetKey(boost) && CurrentFuel > 0f && Time.timeScale > 0f;
        if(IsBoosting)
        {
            CurrentFuel = Mathf.Max(0f, CurrentFuel - Time.deltaTime);
            FuelBar.fillAmount = CurrentFuel / FuelCap;
        }

    }
    public void RefillFuel()
    {
        CurrentFuel = FuelCap;
        FuelBar.fillAmount = 1f;
    }
    void FixedUpdate()
    {
        myRigid.linearVelocity = new Vector2(movementX * moveSpeed, myRigid.linearVelocity.y);

        if(IsBoosting)
        {
            if (!myPart.isEmitting) //plays perticle system only when boosting
                myPart.Play();
        }
        else
        {
            if (myPart.isEmitting)
            {
                myPart.Stop();
            }
        }
    }
}
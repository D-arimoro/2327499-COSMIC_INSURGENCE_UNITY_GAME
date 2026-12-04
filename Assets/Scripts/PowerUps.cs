using System.Xml.Serialization;
using UnityEngine;

public class PowerUps : MonoBehaviour
{
    public static bool FullHP { get; private set; }
    
    private void Awake()
    {
        FullHP = false; //default powerup state
    }

   
    public void ChooseFullHp()
    {
        FullHP = true; 
    }

    public static void UseFullHP()
    {
        FullHP = false;
    }
}


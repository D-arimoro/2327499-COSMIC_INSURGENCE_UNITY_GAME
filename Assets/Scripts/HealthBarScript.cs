using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HealthBarScript : MonoBehaviour
{
    [SerializeField] private float collisionDamage = 20f; //sets collisionDamage amount //class can be adjusted in unity inspector
    [SerializeField] private Image healthBar; //class can be adjusted in unity inspector
    private float fullBar = 120f; 
    private KeyCode PowerUp = KeyCode.Space; //powerup keybind
    [SerializeField] private Image FullHPPowerUpIcon;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthBar.fillAmount = fullBar / 120F; //sets full health
        FullHPPowerUpIcon.gameObject.SetActive(PowerUps.FullHP);
    }

    private void Update()
    {
        if (Time.timeScale == 0f || !Input.GetKeyDown(PowerUp)) //conditions for powerup
            return;
        if (!PowerUps.FullHP || fullBar <= 0f || fullBar >= 120f) //conditionsa for powerup
            return;
        fullBar = 120f; // restores healthbar to max
        healthBar.fillAmount = 1f; // restores visual hp bar
        PowerUps.UseFullHP();
        FullHPPowerUpIcon.gameObject.SetActive(false); //Hides fullhp powerup icon after use
    }

    public void TakeDamage() 
    {
        if (fullBar <= 0f)
        {
            return;
        }
        fullBar = Mathf.Clamp(fullBar - collisionDamage, 0f, 120f); //damage calculation
        healthBar.fillAmount = fullBar / 120f;
        if (fullBar <= 0f) //player dies
        {
            SceneManager.LoadScene("LoseScreen");
        }
    }

}

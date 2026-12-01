using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    [Header("Economie")] 
    [SerializeField] private int money = 150;
    
    [Header("Vies")]
    [SerializeField] private int lives = 20;
    
    private bool isGameOver = false;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    public int GetMoney()
    {
        return money;
    }
    public int GetLives()
    {
        return lives;
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    public bool Spend(int cost)
    {
        if (money < cost)
        {
            return false;
        }
        
        money -= cost;
        return  true;
    }

    public void AddMoney(int amount)
    {
        money += amount;
    }

    public void LoseLife(int amount)
    {
        if (isGameOver) return;
        
        lives -= amount;
        if (lives <= 0)
        {
            lives = 0;
            //EndGame(false);
        }
        
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

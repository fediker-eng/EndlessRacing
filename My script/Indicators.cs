// https://www.youtube.com/c/Maximple
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Indicators : MonoBehaviour
{
    
    public Image BenzImage, waterBar, BenzIcon;
    public float waterAmount = 100;
    public float secondsToEmptyWater = 120f;
    public Color newColor = Color.red;
    public Color standartColor = Color.green;
    public Color gasolineColor = Color.white;
    public string targetTag = "Enemy";
    public string targetTagTag = "Many";
    public int addBenz = 5;
    public int addMoney = 10;
    public GameObject objectToDestroy;
    public GameObject TextGasolineOut;

    public Text StandartText;
    public InputField inputField;
    public Text CarName;
    public InputField inputField1;
    public Text StandartText2;
    public InputField inputField2;
    public GameObject GamePanel;
    public GameObject moneyPanel;
    public Text myTextComponent;
    public static int Score = 100;
    public float addBenzCost = 15;
    public GameObject AddBenzineButton;
    public float delay = 5f;
    public Text BonusText;
    

    
    
    // Start is called before the first frame update
    void Start()
    {


        TextGasolineOut.SetActive(false);
        BenzIcon.color = standartColor;
        
        myTextComponent.text = "" + Score;
        
        waterBar.fillAmount = waterAmount / 100;
        if (StandartText == null)
        {
            StandartText = GetComponent<Text>();
        }
        if (inputField == null)
        {
            inputField = GetComponent<InputField>();
        }
        GamePanel.SetActive(false);
        moneyPanel.SetActive(false);
        BonusText.text = "" + ButtonIndicators.Bonus;
        

        
    }

       private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(targetTag))
        {
            
            if (objectToDestroy != null)
            {
                
                Destroy(other.gameObject);
                ButtonIndicators.Bonus += addMoney;
                BonusText.text = "" + ButtonIndicators.Bonus;



            }
            
            
             
        } 
        
    }

    // Update is called once per frame
    void Update()
    {

        
        myTextComponent.text = "" + Score;
               if (waterAmount > 0)
        {
            waterAmount -= 100 / secondsToEmptyWater * Time.deltaTime;
            waterBar.fillAmount = waterAmount / 100;
        }

        if(waterAmount <= 30){
            BenzImage.color = newColor;
            BenzIcon.color = newColor;
            TextGasolineOut.SetActive(true);

        }
        else{
            BenzImage.color = standartColor;
            BenzIcon.color = standartColor;
            TextGasolineOut.SetActive(false);
            
        }
        if(waterAmount > 100){
            waterAmount = 100;
        }
        if(waterAmount <= 0){
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if (StandartText != null && inputField != null)
        {
            StandartText.text = inputField.text;
        }
        if (CarName != null && inputField1 != null)
        {
            if(!GamePanel.activeSelf){
                CarName.text = inputField1.text;
            }
            
            
        }
        if (StandartText2 != null && inputField2 != null)
        {
            StandartText2.text = inputField2.text;
        
        }
        

        
        if(Input.GetKeyDown(KeyCode.Escape)){
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if(Score >= 350){
            Score = 350;
            myTextComponent.text = "" + Score;

        }
        if(GamePanel.activeSelf){
            Time.timeScale = 0;
            
        }
        else{
            Time.timeScale = 1;
        }
        
        if(moneyPanel.activeSelf){
            Time.timeScale = 0;
            TextGasolineOut.SetActive(false);

        }
        else{
            Time.timeScale = 1;
            
            
        }

        
        
        

        



    }
        public void OnButtonClick(){
        Score -= 10;
        myTextComponent.text = "" + Score;
        waterAmount += addBenzCost;
        BenzImage.color = standartColor;
        if(waterAmount <= 30){
            BenzImage.color = newColor;
            
        }

        if(Score < 1){
            waterAmount -= 100 / secondsToEmptyWater * Time.deltaTime;
            waterBar.fillAmount = waterAmount / 100;
            myTextComponent.text = "0";
            AddBenzineButton.SetActive(false);
        }
        
        

    }
    public void OnButtonClickBonus(){
        Score += ButtonIndicators.Bonus;
        ButtonIndicators.Bonus -= ButtonIndicators.Bonus;
        BonusText.text = "" + ButtonIndicators.Bonus;
        
    }


    
    
 
}

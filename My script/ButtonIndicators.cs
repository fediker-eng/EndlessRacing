using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ButtonIndicators : MonoBehaviour
{
    public Image MoneyButton;
    public Image CarsButton;
    public Color AllsColor = Color.white;
    public Color carsColorClicked = Color.white;
    public GameObject MoneyTextPanel;
    public static int Bonus = 0;
    public GameObject BonusTextPanel;
    
 
    // Start is called before the first frame update
    void Start()
    {
        BonusTextPanel.SetActive(false);
        CarsButton.color = AllsColor;
        
        MoneyTextPanel.SetActive(true);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnButtonClick(){
        CarsButton.color = carsColorClicked;
        MoneyButton.color = AllsColor;
        MoneyTextPanel.SetActive(false);
        BonusTextPanel.SetActive(true);
    }
    public void OnButtonClickMoney(){
        MoneyButton.color = carsColorClicked;
        CarsButton.color = AllsColor;
        MoneyTextPanel.SetActive(true);
        BonusTextPanel.SetActive(false);
    }
    
}

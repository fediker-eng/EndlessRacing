using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class Checkpoint : MonoBehaviour
{
    public string Tag = "Point";
    public Text MyScore;
    public int Varota = 0;
    public GameObject Object;
    private bool hasBeenTriggered = false;
    // Start is called before the first frame update
    void Start()
    {
        UpdateScoreText();
    }
    private void OnTriggerEnter(Collider other)
    {
        if(!hasBeenTriggered){
            if (other.gameObject.CompareTag(Tag))
            {   
                Destroy(other.gameObject);
                Varota++; 
                UpdateScoreText();
                hasBeenTriggered = true;
            
            
            
             
            } 
        }

        
    }
    // Update is called once per frame
    void Update()
    {
        hasBeenTriggered = false;

    }
    void UpdateScoreText(){
        MyScore.text = "Arch: " + Varota + "/12";
    }
}

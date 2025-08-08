using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WaterCollider : MonoBehaviour
{
    public string waterTag = "WC";
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        
            if (other.gameObject.CompareTag(waterTag))
            {   
                loadWater();
            }

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void loadWater(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }
}

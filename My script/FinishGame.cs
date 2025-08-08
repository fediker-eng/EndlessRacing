using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishGame : MonoBehaviour
{
    public string FinTag = "Finish";
    public GameObject Finished;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(FinTag))
        {   
            DelayLoad();             
        } 
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void DelayLoad(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }
}

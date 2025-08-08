using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideMahager : MonoBehaviour
{
    public GameObject TextPanel;
    public GameObject SetingsPanel;
    // Start is called before the first frame update
    void Start()
    {
        TextPanel.SetActive(false);
        SetingsPanel.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
       
        
    }
}

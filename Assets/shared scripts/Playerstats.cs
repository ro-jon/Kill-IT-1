using System.Collections.Generic;
using UnityEngine;

public class Playerstats : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Dictionary<string ,int> stats = new Dictionary<string ,int>();
      void Start()
    {
        stats["Jump"] = 0;
        stats["Punch"] = 0;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

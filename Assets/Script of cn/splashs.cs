using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class splashs : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(change());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator change()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(1);
    }
    
}

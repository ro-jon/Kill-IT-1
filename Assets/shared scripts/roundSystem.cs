using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;


public class roundSystem : MonoBehaviour
{
    public GameObject Round;
    public TextMeshProUGUI roundText;
    public GameObject Enemy;
    public GameObject Gs;
    GameOverScript gss;
    public float currentcount;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        gss = Gs.GetComponent<GameOverScript>();

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void NextRound()
    {
        currentcount++;
        on();
        Invoke("off", 2f);





        if (currentcount > 2)
        {


            gss.showWin();
            Round.SetActive(false);

            return;



        } 
    }
         void on()
        {
            Round.gameObject.SetActive(true);
            roundText.text = "Round" +  currentcount;
        }
        void off()
        {
            Round.gameObject.SetActive(false);
        }

    }

using TMPro;
using UnityEngine;
using TMPro;

public class StatsUI : MonoBehaviour
{
    public GameObject[] StatsSlot;
    public CanvasGroup statsCanvas;
    private bool statsOpen = false;
    private void Start() {
        UpdateAllState();
    }
    private void Update()
    {
        if (Input.GetButtonDown("ToggleStats"))
        {
            if(statsOpen)
            
                {
                    Time.timeScale =1 ;
                    UpdateAllState();
                    statsCanvas.alpha = 0 ;
                    statsOpen =false;
                }
            else
            {
                Time.timeScale =0 ;
                UpdateAllState();
                statsCanvas.alpha = 1 ;
                statsOpen =true;
            }
        }
    }

    public void UpdateDamege(){

        StatsSlot[0].GetComponentInChildren<TMP_Text>().text = "Damage : " + StateManager.Instance.damage;
    }
    public void UpdateSpeed(){

        StatsSlot[1].GetComponentInChildren<TMP_Text>().text = "Speed : " + StateManager.Instance.speed;
    }
    public void UpdateAllState(){

        UpdateDamege();
        UpdateSpeed();
    }

}

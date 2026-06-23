using TMPro;
using UnityEngine;

public class learningTernary : MonoBehaviour
{

    private TextMeshProUGUI winText;
    [SerializeField] bool isWin;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        winText = GetComponent<TextMeshProUGUI>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // syntax
        //result    =   condition ? expressionIfTrue : expressionIfFalse;
        winText.text = isWin == true ?  "You win" : "You lose";

        // if(isWin)
        // {
        //     winText.text = "you win";
        // }
        // else
        // {
        //     winText.text = "you lose";
        // }
    }
}

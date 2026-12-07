using Unity.VisualScripting;
using UnityEngine;

public class AniGoalKeeper : MonoBehaviour
{
    private int score = 0;
    [SerializeField] private TMPro.TextMeshProUGUI text;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;
        score ++;
        text.text = score.ToString();
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class Food : MonoBehaviour
{
    public Score score;
    public TextMeshProUGUI score_ui;
    private void setPosition()
    {
        float x_pos = Random.Range(-8.0f, 8.0f);
        float y_pos = Random.Range(-4.5f, 4.5f);
        transform.position = new Vector3(x_pos, y_pos, 0.0f);   
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            score.score += 1;
            score_ui.text = score.score.ToString();
            setPosition();
        }
    }
    private void Start()
    {
        setPosition();
    }
}

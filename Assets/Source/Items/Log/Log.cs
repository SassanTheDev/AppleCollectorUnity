using UnityEngine;
using TMPro;
public class Log : MonoBehaviour
{
    string direction;
    float speed;
    public TextMeshProUGUI score_ui;
    public Score score;
    private void setDirection()
    {
       int random_num = Random.Range(0,2);
        if(random_num == 0)
        {
            direction = "left";
        }
        else
        {
            direction = "right";
        }
    }

    private void setSpeed()
    {
        speed = Random.Range(5.0f,15.0f);
    }

    private void setPosition()
    {
        float y_pos = Random.Range(-5.4f, 5.4f);
        if (direction == "left")
        {
            transform.position = new Vector3(-10.0f, y_pos, 0.0f);
        }
        else
        {
            transform.position = new Vector3(10.0f, y_pos, 0.0f);
        }
    }
    private void Start()
    {

        setDirection();
        setSpeed();
        setPosition();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            score.score = 0;
            score_ui.text = score.score.ToString();
        }
    }
    private void Update()
    {
        if (direction == "left")
        {
            if (transform.position.x > 10.0f)
            {
                Destroy(gameObject);
            }
            else
            {
                transform.position += Vector3.right * Time.deltaTime * speed;
            }
        }
        else
        {
            if (transform.position.x < -10.0f)
            {
                Destroy(gameObject);
            }
            else
            {
                transform.position += Vector3.left * Time.deltaTime * speed;
            }
            
        }
    }
}

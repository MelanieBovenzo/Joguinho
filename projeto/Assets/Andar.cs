using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] int velocidade;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector2(3f,-3f);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mover = new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), 0);
        transform.Translate(mover * velocidade * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            transform.localScale = new Vector2(2f,2f);
        }
        else
        {
            if (Input.GetKeyUp(KeyCode.LeftControl))
            {
                transform.localScale = new Vector2(1f, 1f);
            }
        }

        if (transform.position.x > 5 || transform.position.x < -5 || transform.position.x > 3 || transform.position.x < -3)
        {
            transform.position = new Vector2(0f, 0f);
        }
    }
}

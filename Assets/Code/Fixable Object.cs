using UnityEngine;

public class FixableObject : MonoBehaviour
{
    private SpriteRenderer SR;
    public bool Repaired = false;
    private bool Canfix = false;
    public Sprite repaired;
    public Playermain Playerscript;

    void Start()
    {
        SR = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Canfix && Input.GetKeyDown(KeyCode.E) && !Repaired)
        {
            Repaired = true;
            Playermain.Fixed_items++;
        }
        if (Repaired)
        {
            SR.sprite=repaired;
            SR.color = Color.orange;
        }
        if (!Repaired)
        {
            SR.color = Color.white;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if(!Repaired){
            other.GetComponent<Playermain>().johnny=true;
            }
            Canfix = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<Playermain>().johnny=false;
            Canfix = false;
        }
    }
}

using UnityEngine;

public class bullet : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D target)
    {
        if (target.gameObject.tag == "Player")
        {
            Destroy(gameObject);
        }

        if (target.gameObject.tag == "Ground")
        {
            Destroy(gameObject);
        }

        if (target.gameObject.tag == "deadly")
        {
            Destroy(gameObject);
        }
    }
}
    
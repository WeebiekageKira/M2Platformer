using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class FallingPlatform : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float timeBeforeFall;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            transform.AddComponent<Rigidbody2D>();
            Destroy(transform.parent.gameObject, 3);
        }
    }
}

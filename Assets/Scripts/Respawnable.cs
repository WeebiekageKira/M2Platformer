using UnityEngine;
using System.Collections;
public class Respawnable : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Collider2D col;
    private SpriteRenderer spriteRenderer;

    public float timeBeforeRespawn;

    private void Start()
    {
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Hide()
    {
        col.enabled = false;
        spriteRenderer.enabled = false;
        StartCoroutine(EnableAgain());
    }

    public IEnumerator EnableAgain()
    {
        yield return new WaitForSeconds(timeBeforeRespawn);
        col.enabled = true;
        spriteRenderer.enabled = true;
    }
}

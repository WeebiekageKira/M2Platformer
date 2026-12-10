using UnityEngine;
using TMPro;
public class Coin : MonoBehaviour
{

    public AudioClip coinSFX;
    public int coinsToGive;
    private TextMeshProUGUI coinText;

    private Respawnable respawnable;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        coinText = GameObject.FindWithTag("CoinText").GetComponent<TextMeshProUGUI>();

        respawnable = GetComponent<Respawnable>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Player player = collision.gameObject.GetComponent<Player>();
            player.coins += coinsToGive;
            player.PlaySFX(coinSFX, 0.4f);
            coinText.text = player.coins.ToString();
            respawnable.Hide();
        }

    }
}

using UnityEngine;
using UnityEngine.UI;
public class LevelButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int level;
    void Start()
    {
        Button btn = GetComponent<Button>();

        if (PlayerPrefs.GetInt("LevelReached") < level)
        {
            btn.interactable = false; 
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

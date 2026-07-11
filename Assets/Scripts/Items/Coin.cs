using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Nhặt {value} xu!");
            Destroy(gameObject);
        }
    }
}

using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpikeTrap : MonoBehaviour
{
    public int damage = 10;
    public float activeDuration = 2f;
    public float inactiveDuration = 2f;
    
    private bool isActive = false;
    private SpriteRenderer sr;
    private List<Collider2D> objectsInTrap = new List<Collider2D>();

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(TrapCycle());
    }

    IEnumerator TrapCycle()
    {
        while (true)
        {
            // Trạng thái tắt (Gai thụt xuống)
            isActive = false;
            if (sr != null) sr.color = new Color(0.5f, 0.5f, 0.5f, 0.5f); // Làm mờ để giả lập gai đang thụt xuống
            yield return new WaitForSeconds(inactiveDuration);

            // Trạng thái bật (Gai nhô lên)
            isActive = true;
            if (sr != null) sr.color = Color.white; // Sáng lên
            
            // Gây sát thương cho những ai đang đứng trên bẫy lúc gai nhô lên
            for (int i = objectsInTrap.Count - 1; i >= 0; i--)
            {
                if (objectsInTrap[i] != null)
                {
                    DealDamage(objectsInTrap[i]);
                }
                else
                {
                    objectsInTrap.RemoveAt(i);
                }
            }
            
            yield return new WaitForSeconds(activeDuration);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            if (!objectsInTrap.Contains(other))
            {
                objectsInTrap.Add(other);
            }

            if (isActive)
            {
                DealDamage(other);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (objectsInTrap.Contains(other))
        {
            objectsInTrap.Remove(other);
        }
    }

    void DealDamage(Collider2D target)
    {
        if (target.CompareTag("Player"))
        {
            // Tương lai nếu có PlayerHealth, gọi hàm ở đây
            Debug.Log($"Player bị gai đâm mất {damage} máu!");
        }
        else
        {
            EnemyBase enemy = target.GetComponent<EnemyBase>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Debug.Log($"{enemy.enemyName} bị gai đâm mất {damage} máu!");
            }
        }
    }
}

using System.Collections;
using System.Xml.Linq;
using TMPro;
using UnityEngine;

public class PlayerTarget : MonoBehaviour
{
    private Animator _animator;
    public float WaitBeforeFading = 10f;
    public TextMeshProUGUI text;
    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }
    public float health = 50f;
    private int Maxhealth;

    private void Start()
    {
        Maxhealth = 100;
    }
    public void TakeEnemyDamage(float amount)
    {
        health -= amount;
        if (health <= 0f)
        {
            Die();
        }
    }

    public void Update()
    {
        text.SetText(health + "/" + Maxhealth);
    }
    void Die()
    {

        GetComponent<BoxCollider>().enabled = false;
        Destroy(gameObject, WaitBeforeFading);
    }

}

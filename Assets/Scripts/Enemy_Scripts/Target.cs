using System.Collections;
using System.Xml.Linq;
using TMPro;
using UnityEngine;

public class Target : MonoBehaviour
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
    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0f)
        {
            _animator.SetTrigger(name: "death");
            Die();
        }
    }

    public void Update()
    {
        text.SetText(health + "/" + Maxhealth);
    }
    void Die ()
    {
        //En caso de no encontrar mejor solucion, incluir scripts de otros enemigo
        GetComponent<StationaryEnemy>().enabled = false;
        GetComponent<EnemyAI>().enabled = false;
        GetComponent<DientesBehaviour>().enabled = false;

        GetComponent<BoxCollider>().enabled = false;
        Destroy(gameObject,WaitBeforeFading);
    }

}

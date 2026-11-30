using System.Collections;
using System.Xml.Linq;
using UnityEngine;

public class Target : MonoBehaviour
{
    private Animator _animator;
    public Transform _CharacterAI;
    private bool _isDead;
    public float WaitBeforeFading = 10f;
    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }
    public float health = 50f;
    public void TakeDamage (float amount)
    {
        health -= amount;
        if (health <= 0f)
        {
            _animator.SetTrigger(name: "death");
            Die();
        }
    }
    void Die ()
    {
        //En caso de no encontrar mejor solucion, incluir scripts de otros enemigo
        GetComponent<DientesBehaviour>().enabled = false;

        GetComponent<BoxCollider>().enabled = false;
        Destroy(gameObject,WaitBeforeFading);
    }

}

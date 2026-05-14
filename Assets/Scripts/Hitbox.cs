using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public int damage = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Chivato 1: ¿Se activa el trigger?
        Debug.Log("EL HITBOX TOCÓ ALGO: " + other.name);

        p2_0 p2 = other.GetComponent<p2_0>();
        if (p2 != null)
        {
            // Chivato 2: ¿Encontró el script del P2?
            Debug.Log("DETECTADO P2, LLAMANDO A TAKEDAMAGE");
            p2.TakeDamage(damage);
        }

        aversieslabuena p1 = other.GetComponent<aversieslabuena>();
        if (p1 != null)
        {
            // Chivato 3: ¿Encontró el script del P1?
            Debug.Log("DETECTADO P1, LLAMANDO A TAKEDAMAGE");
            p1.TakeDamage(damage);
        }
    }
}
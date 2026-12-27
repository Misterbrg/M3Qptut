using UnityEngine;

public class EnemyTest : MonoBehaviour
{
    [Header("Debogage test dégats ennemis")]
    [Tooltip("Ennemie ciblé pour le teste")]
    // Ennemis visé pour le teste
    [SerializeField] private CEnemy et_enemy;

    // Valeurs de dégats de test

    [Tooltip("Degats envoyé pour l'ennemie ciblé")]
    [SerializeField] private float et_test_damage;

    // Methode qui teste les dégats sur les ennemies
    [ContextMenu("Test Damage")]
    void et_testDamage()
    {
        et_enemy.e_takeDamage(et_test_damage);
    }

    // Methode qui teste les mouvements sur les ennemies
    private CEnemyMovement et_getMovement()
    {
        if (et_enemy == null)
        {
            Debug.LogError("Aucun ennemi ciblé.", this);
            return null;
        }

        return et_enemy.GetComponent<CEnemyMovement>();
    }

    [ContextMenu("Stop Movement")]
    void et_stopMovement()
    {
        CEnemyMovement movement = et_getMovement();

        if (movement != null)
            movement.e_stopMovement();
    }

    [ContextMenu("Resume Movement")]
    void et_resumeMovement()
    {
        CEnemyMovement movement = et_getMovement();

        if (movement != null)
            movement.e_resumeMovement();
    }

    [ContextMenu("Check Destination")]
    void et_checkDestination()
    {
        CEnemyMovement movement = et_getMovement();

        if (movement != null)
            Debug.Log($"Destination atteinte : {movement.e_hasReachedDestination()}", this);
    }

}

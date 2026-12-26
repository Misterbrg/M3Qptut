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

}

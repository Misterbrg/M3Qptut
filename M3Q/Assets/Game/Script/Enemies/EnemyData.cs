using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class CEnemyData : ScriptableObject
{
    [Header("Identité de l'ennemie")]
    // ID de l'ennemie
    [Tooltip("ID de l'ennemie")]
    [SerializeField] private int e_enemyID;

    // Nom de l'ennemie
    [Tooltip("Nom l'ennemie")]
    [SerializeField] private string e_enemyName;

    [Header("Caracteristique de l'ennemi")]

    // Vie maximale de l'ennemie
    [Tooltip("Vie max de l'ennemi")]
    [Min(1f)]
    [SerializeField] private float e_maxHealth;

    // Vitesse de déplacement de l'ennemie
    [Tooltip("Vitesse de déplacement l'ennemi")]
    [Min(0f)]
    [SerializeField] private float e_movementSpeed;

    // Point de protection d'armure de l'ennemie entre 0 et 0.999
    [Tooltip("Pourcentage de protectionn de l'ennemi à une attaques")]
    [Range(0f, 0.999f)]
    [SerializeField] private float e_armor;

    [Header("Attaques de l'ennemie")]

    // Degat que l'ennemie inflige à la base
    [Tooltip("Degat que l'ennemi inflige à la base")]
    [Min(0f)]
    [SerializeField] private float e_baseDamage;

    // Intervalle entre les différentes attaques
    [Tooltip("Intervalle entre 2 attaque de l'ennemi")]
    [Min(0.01f)]
    [SerializeField] private float e_attackInterval;

    [Header("Prefab de l'ennemie")]

    // Prefab de l'ennemies
    [Tooltip("Prefab de l'ennemi")]
    [SerializeField] private GameObject e_enemyPrefab;

    // Getters

    public int EnemyID => e_enemyID;
    public string EnemyName => e_enemyName;
    public float MaxHealth => e_maxHealth;
    public float MovementSpeed => e_movementSpeed;
    public float Armor => e_armor;
    public float BaseDamage => e_baseDamage;
    public float AttackInterval => e_attackInterval;
    public GameObject EnemyPrefab => e_enemyPrefab;
}

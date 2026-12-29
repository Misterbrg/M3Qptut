using UnityEngine;

[CreateAssetMenu(fileName = "TowerData", menuName = "Scriptable Objects/TowerData")]
public class CTowerData : ScriptableObject
{
    [Header("Identité de la tour")]

    [Tooltip("Identifiant de la tour")]
    [SerializeField] private int t_towerID;

    [Tooltip("Nom de la tour")]
    [SerializeField] private string t_towerName;

    [Header("Caractéristiques de la tour")]

    [Tooltip("Points de vie maximaux de la tour")]
    [Min(1f)]
    [SerializeField] private float t_maxHealth;

    [Header("Attaques de la tour")]

    [Tooltip("Dégâts de base infligés par la tour")]
    [Min(0f)]
    [SerializeField] private float t_baseDamage;

    [Tooltip("Portée d'attaque de la tour")]
    [Min(0f)]
    [SerializeField] private float t_baseRange;

    [Tooltip("Intervalle entre deux attaques, en secondes")]
    [Min(0.01f)]
    [SerializeField] private float t_baseAttackInterval;

    [Header("Prefab de la tour")]
²
    [Tooltip("Prefab associé à la tour")]
    [SerializeField] private GameObject t_towerPrefab;

    // Getters

    public int TowerID => t_towerID;
    public string TowerName => t_towerName;
    public float MaxHealth => t_maxHealth;
    public float BaseDamage => t_baseDamage;
    public float BaseRange => t_baseRange;
    public float BaseAttackInterval => t_baseAttackInterval;
    public GameObject BasePrefab => e_enemyPrefab;
}
}

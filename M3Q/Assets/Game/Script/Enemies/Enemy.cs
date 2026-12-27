using UnityEngine;

public class CEnemy : MonoBehaviour
{
    [Header("Données de l'ennemi")]
    [Tooltip("Données de l'ennemi")]
    [SerializeField] private CEnemyData e_enemyData;
    // Les points de vie de l'ennemie
    protected float e_healthPoints;
    // La protection de l'ennemie (0.001 à 0.999)
    protected float e_armor;
    // Les dégats qu'il produit à la base
    protected float e_damage;
    // Son intervalle entre deux attaques
    protected float e_attackInterval;

    // Getters

    public float MovementSpeed => e_enemyData.MovementSpeed;

    // Initialisation des données appartir de e_enemyData
    void e_initialize()
    {
        // On vérifie que e_enemyData n'est pas nul puis on initalise les valeurs
        if (e_enemyData != null)
        {
            e_healthPoints = e_enemyData.MaxHealth;
            e_armor = e_enemyData.Armor;
            e_damage = e_enemyData.BaseDamage;
            e_attackInterval = e_enemyData.AttackInterval;
        }
        // Sinon on renvoie un message d'erreur
        else
        {
            Debug.LogError($"Échec de l'initialisation de l'ennemi {gameObject.name} : CEnemyData est manquant.", this);
        }
    }
    // Methode qui récéptionne les dégats

    public void e_takeDamage(float damage)
    {
        if (damage < 0)
        {
            Debug.LogError($"Échec de la réception des dégâts pour {gameObject.name}: la valeur est inférieure à zéro.", this);
        }
        else if ((e_enemyData == null))
        {
            Debug.LogError($"Échec de la réception des dégâts pour {gameObject.name}: e_enemyData doit être complet.", this);
        }
        else
        {
            // On calcule les dagats reçus selon l'armure et on retire la vie selon les dagat reçus
            float damageReceived = damage * (1 - e_armor);

            // On verifie si les points de vie de décende sous 0
            e_healthPoints = Mathf.Max(0f, e_healthPoints - damageReceived);
            Debug.Log($"L'ennemie {gameObject.name} prend {damageReceived} et à {e_healthPoints}");
            
            // On vériefie sit les PV sont en dessous de 0
            if (e_isDead())
            {
                e_die();
            }
        }
    }
    public bool e_isDead()
    {
        // On retourne True si les points de vie atteigne 0 sinon False
        return e_healthPoints <= 0f;
    }

    private void e_die()
    {
        Debug.Log($"L'ennemie {gameObject.name} est mort.", this);
        Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        e_initialize();
    }
}

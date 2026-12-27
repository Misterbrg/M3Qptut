using UnityEngine;

public class CEnemyMovement : MonoBehaviour
{
    [Header("Gestion du chemin de l'enemies")]
    // Le chemin que empreinte les ennemies
    [Tooltip("Chemin que l'ennemie empreinte")]
    [SerializeField] private CPath e_path;

    // VARIABLE INNACESSIBLE DEPUIS UNITY

    // L'ennemie concerner
    private CEnemy e_enemy;
    // L'indice où du waypoint ou l'ennemie se trouve (non accessible)
    private int e_currentWaypointIndex;
    // La vitesse de l'ennemie (non accessible et dépend de CEnemyData
    private float e_speed;
    // Si l'ennemie est en cours de déplacement
    private bool e_activeMovement;
    // Si l'ennemie a terminer son parcourts
    private bool e_finalDestination;

    // Controle de déplacement
    public void e_stopMovement()
    {
        // Arrête le déplacement
        e_activeMovement = false;
    }
    public void e_resumeMovement()
    {
        // Réactive le déplacement si le chemin est valide et que la desination fianle n'estn pas attiente
        if ((e_enemy != null && e_path != null && e_path.isValid() && e_path.isValidIndex(e_currentWaypointIndex) && !e_finalDestination))
        {
            e_activeMovement = true;
        }
        else
        {
            Debug.LogError($"Échec de la reprise du déplacement de l'ennemi {gameObject.name} : e_path est incohérent.", this);
            return;
        }
    }
    public bool e_hasReachedDestination()
    {
        return e_finalDestination;
    }

    void Start()
    {
        // On initalise l'enemie on le récupérent depuis sont l'ennemie
        e_enemy = GetComponent<CEnemy>();
        
        e_finalDestination = false;

        if (e_enemy != null)
        {
            // On récupère le speed de EnemyData déjà enregister
            e_speed = e_enemy.MovementSpeed;
        }
        else
        {
            Debug.LogError($"Échec de l'initialisation du déplacement de l'ennemi {gameObject.name} : CEnemy est manquant.", this);
            return;
        }
        if (e_path == null || !e_path.isValid())
        {
            Debug.LogError($"Échec de l'initialisation du déplacement de l'ennemi {gameObject.name} : e_path est incohérent.", this);
            return;
        }
        // On initialise l'indice corent de wyapoint ou se trouve l'ennmie et son bool pour activé le deplacement
        e_currentWaypointIndex = 0;
        e_activeMovement = true;

        return;
    }
    void Update()
    {
        if (e_activeMovement && e_path.isValidIndex(e_currentWaypointIndex))
        // On déplace uniquement l'ennemie si il peut se déplace et qu'il a un indice valide
        {
            Vector3 waypointPosition = e_path.getWaypoint(e_currentWaypointIndex).position;
            transform.position = Vector3.MoveTowards(transform.position, waypointPosition, e_speed * Time.deltaTime);


            // Si on atteint le waypoint, on rajoute +1 à currentWaypointIndex
            if (transform.position == waypointPosition)
            {
                e_currentWaypointIndex++;
            }
            if (!e_path.isValidIndex(e_currentWaypointIndex))
            {
                e_activeMovement = false;
                e_finalDestination = true;
            }
        }
    }
}

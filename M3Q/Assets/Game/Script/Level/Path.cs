using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

public class CPath : MonoBehaviour
{
    [Header("Waypoints")]
    [Tooltip("Liste des waypoints")]
    [SerializeField] private List<Transform> p_waypoints = new List<Transform>();

    // Vérificateur
    public bool isValid()
    {
        // Vérifie si le tableau est valide
        if (p_waypoints.Count == 0)
        {
            // Si la liste est vide on retourne false
            return false;
        }
        foreach (Transform waypoint in p_waypoints)
        {
            if (waypoint == null)
            {
                return false;
            }
        }
        return true;
    }
    public bool isValidIndex(int index)
    {
        // Vérifie si l'indice est bien bornée
        if (index < 0 || index >= getWaypointCount())
        {
            return false;
        }
        return true;
    }

    // Getters

    public Transform getWaypoint(int index)
    {
        // On retourne le waypoint en question
        if (!isValidIndex(index))
        {
            // Si index n'est pas entre 0 et la borne de maximal de la liste on renvoie un message d'erreur
            Debug.LogError($"Échec de l'accès à l'indice de la liste de waypoints dans {gameObject.name} : l'indice dépasse les bornes.", this);
            return null;
        }
        return p_waypoints[index];
    }
    
    public int getWaypointCount()
    {
        // On retourne la longeur de la list des waypoints
        return p_waypoints.Count;
    }
}

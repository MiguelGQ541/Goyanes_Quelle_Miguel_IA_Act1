using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    private NavMeshAgent agent;

    [SerializeField] private Transform player;

    [SerializeField] private float detectionDistance;
    [SerializeField] private float separationWeight;
    [SerializeField] private LayerMask enemyLayer;

    private static List<Enemy> enemies = new List<Enemy>(); //Lista con todos los enemigos
    private float separationMultiplier; //Multiplicador para la fuerza de los steering en funcion del orden de distancia

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemies.Add(this);
    }

    private void Update()
    {
        Chase(); //Todos los enemigos siguen al jugador

        if (IsSecondClosestEnemy()) 
        {
            separationMultiplier = 1f; //El 2 enemigo tiene un multiplicador de steering normal, por lo que evitara seguir al primero en muchos casos

            if (IsFarFromEnemy()) //Solo se aplican las steering forces si este esta mas lejos que del jugador que de los otros enemigos 
            {
                ApplySteering();
            }
        }
        else if (IsFarthestEnemy())
        {
            separationMultiplier = 2f; //El 3 enemigo tiene un multiplicador de steering mas fuerte, es decir, se dedica a bloquear rutas

            if (IsFarFromEnemy())
            {
                ApplySteering();
            }
        }
    }

    private void Chase() //Comportamiendo basico de perseguir al jugador con el use de navMesh
    {
        agent.SetDestination(player.position);
    }

    private List<Enemy> GetEnemiesByDistance() //Metodo para ordenar a los enemigos segun la distancia del recorrido del navMesh con respecto al jugador
    {
        List<Enemy> sortedEnemies = new List<Enemy>();

        foreach (Enemy enemy in enemies)
        {
            sortedEnemies.Add(enemy);
        }
        sortedEnemies.Sort((a, b) =>  a.agent.remainingDistance.CompareTo(b.agent.remainingDistance));

        return sortedEnemies;
    }

    private bool IsSecondClosestEnemy() //Bool para indicar si es el segundo enemigo mas cercano o no
    {
        List<Enemy> sortedEnemies = GetEnemiesByDistance();

        return sortedEnemies.Count >= 2 && sortedEnemies[1] == this;
    }

    private bool IsFarthestEnemy() //Bool para indicar si es el tercer enemigo mas cercano o no
    {
        List<Enemy> sortedEnemies = GetEnemiesByDistance();

        return sortedEnemies.Count > 0 && sortedEnemies[sortedEnemies.Count - 1] == this;
    }

    private Vector3 Separation() //Deteccion de otros enemigos por proximidad en el transform y vector de steering
    {
        Collider[] enemies = Physics.OverlapSphere(transform.position, detectionDistance, enemyLayer, QueryTriggerInteraction.Collide);

        Vector3 separation = Vector3.zero;

        HashSet<Enemy> countedEnemies = new HashSet<Enemy>();

        foreach (Collider enemy in enemies)
        {
            Enemy otherEnemy = enemy.GetComponentInParent<Enemy>();

            if (otherEnemy == null || otherEnemy == this || !countedEnemies.Add(otherEnemy))
            {
                continue;
            }

            Vector3 direction = transform.position - otherEnemy.transform.position;
            direction.y = 0f;

            separation += direction.normalized / direction.magnitude;
        }
        return Vector3.ClampMagnitude(separation, 1f);
    }

    private void ApplySteering() //Se aplica el vector calculado
    {
        Vector3 desiredVelocity = agent.desiredVelocity;
        desiredVelocity.y = 0f;

        Vector3 separationVelocity = Separation() * separationWeight * separationMultiplier;

        Vector3 finalVelocity = desiredVelocity + separationVelocity;

        finalVelocity = Vector3.ClampMagnitude(finalVelocity, agent.speed);

        finalVelocity.y = 0f;

        agent.velocity = finalVelocity;
    }

    private bool IsFarFromEnemy() //Bool para detectar si la distancia de la ruta del navMesh de un enemigo con el jugador es mayor que la distancia de la ruta del navMesh con otro enemigo
    {
        foreach (Enemy enemy in enemies)
        {
            if (enemy == this)
            {
                continue;
            }

            NavMeshPath pathToEnemy = new NavMeshPath();

            if (NavMesh.CalculatePath(transform.position, enemy.transform.position, agent.areaMask, pathToEnemy))
            {
                if (pathToEnemy.status != NavMeshPathStatus.PathComplete)
                {
                    continue;
                }

                float distanceToEnemy = 0f;

                Vector3[] corners = pathToEnemy.corners;

                for (int i = 1; i < corners.Length; i++)
                {
                    distanceToEnemy += Vector3.Distance( corners[i - 1], corners[i]
                    );
                }

                if (distanceToEnemy < agent.remainingDistance)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
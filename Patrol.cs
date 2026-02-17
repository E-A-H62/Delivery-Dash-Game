// reference: https://docs.unity3d.com/540/Documentation/Manual/nav-AgentPatrol.html

using UnityEngine;
using System.Collections;

/*This script is used to make the enemy patrol between a set of points
  This should execute in a 2D environment*/

public class Patrol : MonoBehaviour
{
    // fields for the patrol points
    public Transform[] points;
    // fields for the destination point
    private int destPoint = 0;
    private UnityEngine.AI.NavMeshAgent agent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>(); // updated by Unity Hub
        agent.autoBraking = false; // agent moves continuously to the next point without stopping
        agent.updateRotation = false; // agent does not rotate to face the next point
        agent.updateUpAxis = false; // agent does not move up or down

        // checks if the agent is on the nav mesh
        if (!agent.isOnNavMesh)
        {
            Debug.LogError("Agent is not on the nav mesh");
            return;
        }

        // goes to the next point
        GotoNextPoint();
    }

    // Update is called once per frame
    void Update()
    {
        // checks if the agent is on the nav mesh
        if (agent == null || !agent.enabled || !agent.isOnNavMesh) return;
        if (agent.remainingDistance < 0.5f)
            GotoNextPoint();
    }

    void GotoNextPoint()
    {
        // checks if the points are assigned
        if (points.Length == 0 || points == null)
        {
            Debug.LogError("No points assigned to patrol");
            return;
        }

        // sets the destination point
        agent.destination = points[destPoint].position;
        // increments the destination point
        destPoint = (destPoint + 1) % points.Length;
    }
}

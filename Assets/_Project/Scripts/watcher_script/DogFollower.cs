using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class DogFollower : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Follow Settings")]
    public float followDistance = 2f;
    public float updateInterval = 0.2f;

    [Header("Dog Sound")]
    public AudioSource dogAudio;

    private NavMeshAgent agent;
    private bool isFollowing = false;
    private float timer = 0f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (dogAudio == null)
        {
            dogAudio = GetComponent<AudioSource>();

            if (dogAudio == null)
                dogAudio = GetComponentInChildren<AudioSource>(true);
        }

        // Setup moved here from Start() so it can't override playback
        if (dogAudio != null)
        {
            dogAudio.playOnAwake = false;
            dogAudio.loop = true;
            dogAudio.Stop();
        }
        else
        {
            Debug.LogError("DOG AUDIO SOURCE NOT FOUND!");
        }
    }

    void Update()
    {
        if (!isFollowing || player == null)
            return;

        if (!agent.isOnNavMesh)
            return;

        timer += Time.deltaTime;

        if (timer >= updateInterval)
        {
            timer = 0f;

            float distance = Vector3.Distance(
                transform.position,
                player.position
            );

            if (distance > followDistance)
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
            }
            else
            {
                agent.isStopped = true;
            }
        }
    }

    public void StartFollowing()
    {
        if (player == null)
        {
            Debug.LogError("PLAYER IS NOT ASSIGNED!");
            return;
        }

        
        if (dogAudio != null && !dogAudio.gameObject.activeInHierarchy)
        {
            dogAudio.gameObject.SetActive(true);
        }

        isFollowing = true;

        if (agent.isOnNavMesh)
            agent.isStopped = false;
        else
            Debug.LogWarning("DOG IS NOT ON NAVMESH!");

        if (dogAudio == null)
        {
            Debug.LogError("DOG AUDIO IS NOT ASSIGNED!");
            return;
        }

        if (dogAudio.clip == null)
        {
            Debug.LogError("NO AUDIO CLIP ASSIGNED TO DOG!");
            return;
        }

        dogAudio.volume = 1f;
        dogAudio.loop = true;
        dogAudio.Play();

        Debug.Log("DOG APPEARED!");
        Debug.Log("DOG SOUND PLAYING: " + dogAudio.clip.name);
    }
}
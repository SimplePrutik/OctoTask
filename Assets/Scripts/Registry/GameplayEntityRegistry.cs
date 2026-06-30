using System.Collections.Generic;
using UnityEngine;

public class GameplayEntityRegistry : MonoBehaviour
{
    public static GameplayEntityRegistry Instance { get; private set; }

    private readonly HashSet<IGameplayEntity> activeEntities = new();

    public IReadOnlyCollection<IGameplayEntity> ActiveEntities => activeEntities;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void Register(IGameplayEntity entity)
    {
        activeEntities.Add(entity);
    }

    public void Unregister(IGameplayEntity entity)
    {
        activeEntities.Remove(entity);
    }
}
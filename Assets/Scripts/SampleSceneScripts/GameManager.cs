using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace SampleSceneScripts
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private PopupView popupViewPrefab;
        [SerializeField] private SampleEntity entityPrefab;
        [SerializeField] private Button popupButton;
        [SerializeField] private Button activeEntitiesButton;
        [SerializeField] private Transform uiRoot;
        
        private readonly List<SampleEntity> entities = new ();
        private PopupData popupData;

        private void Awake()
        {
            var buttonDatas = new List<PopupButtonData>
            {
                new ("Spawn 1", () => Spawn(1)),
                new ("Remove random", RemoveRandom),
                new ("Remove All", RemoveAll),
                new ("Save Configuration", Save),
                new ("Load Configuration", Load),
            };

            popupData = new PopupData("Great Title", "Awesome description.", buttonDatas);
            popupButton.onClick.AddListener(OpenPopup);
            activeEntitiesButton.onClick.AddListener(LogActiveEntities);
        }

        private void OpenPopup()
        {
            var popup = Instantiate(popupViewPrefab, uiRoot);
            popup.Initialize(popupData);
        }

        private void LogActiveEntities()
        {
            Debug.Log(GameplayEntityRegistry.Instance.ActiveEntities.Count);
        }

        private void Spawn(int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                var entity = Instantiate(entityPrefab);
                entity.Init();
                entities.Add(entity);
            }
        }

        private void RemoveAll()
        {
            foreach (var entity in entities)
            {
                Destroy(entity.gameObject);
            }
            entities.Clear();
        }

        private void RemoveRandom()
        {
            if (entities.Count == 0)
                return;
            var entity = entities[Random.Range(0, entities.Count)];
            Destroy(entity.gameObject);
            entities.Remove(entity);
        }

        private void Save()
        {
            var collectionData = new SampleEntityCollectionData
            {
                SampleEntities = entities.Select(entity => entity.Data).ToList()
            };
            SaveSystem.Save("Entities", collectionData);
        }

        private void Load()
        {
            RemoveAll();
            if (!SaveSystem.TryLoad<SampleEntityCollectionData>("Entities", out var entitiesData))
            {
                Debug.Log("Failed to load entities data");
                return;
            }
            foreach (var entityData in entitiesData.SampleEntities)
            {
                var entity = Instantiate(entityPrefab);
                entity.Init(entityData);
                entities.Add(entity);
            }
        }

        private void OnDestroy()
        {
            popupButton.onClick.RemoveListener(OpenPopup);
            activeEntitiesButton.onClick.RemoveListener(LogActiveEntities);
        }
    }
}
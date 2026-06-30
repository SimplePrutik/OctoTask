using UnityEngine;
using UnityEngine.EventSystems;

namespace SampleSceneScripts
{
    public class SampleEntity : MonoBehaviour, IGameplayEntity, IPointerClickHandler
    {
        public SampleEntityData Data { get; private set; }
        
        public void Init()
        {
            GameplayEntityRegistry.Instance.Register(this);
            transform.localPosition = new Vector3((Random.value - 0.5f) * 10, (Random.value - 0.5f) * 10, 0);
            var randomScale = Random.value + 1;
            transform.localScale = new Vector3(randomScale, randomScale, randomScale);
            Data = new SampleEntityData
            {
                Position = transform.localPosition,
                Size = randomScale
            };
        }

        public void Init(SampleEntityData data)
        {
            GameplayEntityRegistry.Instance.Register(this);
            transform.localPosition = data.Position;
            transform.localScale = Vector3.one * data.Size;
            Data = data;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            GameplayEntityRegistry.Instance.Unregister(this);
        }
    }
}
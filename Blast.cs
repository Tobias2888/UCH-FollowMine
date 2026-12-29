using UnityEngine;

namespace UCHFollowMine
{
    /// <summary>The explosion you see: grows quickly to the size that kills, then fades.</summary>
    internal class Blast : MonoBehaviour
    {
        private const float GrowTime = 0.1f;
        private const float FadeTime = 0.25f;

        private SpriteRenderer art;
        private float fullScale;
        private float age;

        internal static void Create(Vector2 position, float radius)
        {
            var blast = new GameObject("Follow Mine Blast").AddComponent<Blast>();
            blast.transform.position = position;
            blast.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            blast.art = blast.gameObject.AddComponent<SpriteRenderer>();
            blast.art.sprite = FollowMine.BlastSprite;
            blast.art.sortingLayerName = "Effects";
            blast.fullScale = radius / FollowMine.BlastSprite.bounds.extents.x;
            blast.Update();
        }

        private void Update()
        {
            age += Time.deltaTime;
            transform.localScale = Vector3.one * fullScale * Mathf.Lerp(0.3f, 1f, age / GrowTime);
            art.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((age - GrowTime) / FadeTime));
            if (age >= GrowTime + FadeTime)
                Destroy(gameObject);
        }
    }
}

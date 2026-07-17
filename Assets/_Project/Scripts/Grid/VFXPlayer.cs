using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class VFXPlayer : MonoBehaviour
{
    [SerializeField] private ParticleSystem[] consumeEffectPrefabs;

    private Dictionary<int, ParticleSystem> consumeEffectsByColorIndex = new Dictionary<int, ParticleSystem>();

    public void PlayConsumeEffect(Vector3 position, int indexColorToConsume)
    {
        if (consumeEffectPrefabs != null && indexColorToConsume >= 0 && indexColorToConsume < consumeEffectPrefabs.Length)
        {
            ParticleSystem effect = GetEffect(position, indexColorToConsume);
            effect.Play();
            StartCoroutine(ReturnToPoolAfterDelay(effect, indexColorToConsume, effect.main.duration));
        }
    }

    private ParticleSystem GetEffect(Vector3 position, int indexColorToConsume)
    {
        ParticleSystem effect;
        if (consumeEffectsByColorIndex.ContainsKey(indexColorToConsume))
        {
            effect = consumeEffectsByColorIndex[indexColorToConsume];
            effect.transform.position = position;
            effect.gameObject.SetActive(true);
            return effect;
        }

        effect = Instantiate(consumeEffectPrefabs[indexColorToConsume], position, Quaternion.identity);
        consumeEffectsByColorIndex.Add(indexColorToConsume, effect);
        return effect;
    }

    private IEnumerator ReturnToPoolAfterDelay(ParticleSystem effect, int indexColorToConsume, float delay)
    {
        yield return new WaitForSeconds(delay);
        effect.Stop();
        effect.gameObject.SetActive(false);
        if (consumeEffectsByColorIndex.ContainsKey(indexColorToConsume))
        {
            consumeEffectsByColorIndex[indexColorToConsume] = effect;
        }
        else
        {
            consumeEffectsByColorIndex.Add(indexColorToConsume, effect);
        }
    }
}
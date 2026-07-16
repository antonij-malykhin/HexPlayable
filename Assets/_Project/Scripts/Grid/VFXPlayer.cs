using UnityEngine;

public class VFXPlayer : MonoBehaviour
{
    [SerializeField] private ParticleSystem[] consumeEffectPrefabs;
    public void PlayConsumeEffect(Vector3 position, int indexColorToConsume)
    {
        if (consumeEffectPrefabs != null && indexColorToConsume >= 0 && indexColorToConsume < consumeEffectPrefabs.Length)
        {
            ParticleSystem effect = Instantiate(consumeEffectPrefabs[indexColorToConsume], position, Quaternion.identity);
            effect.Play();
        }
    }
}
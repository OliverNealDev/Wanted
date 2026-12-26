using UnityEngine;

public class volumeAssigner : MonoBehaviour
{
    [SerializeField] private bool isMusic;
    [SerializeField] private bool updateFrequently = true;

    // The page has one sound button, so the levels are fixed. Reading them back forty times a second for every tree was most of the work on a phone.
    public const float Music = 0.3f, Effects = 0.3f;

    void Start()
    {
        if (!TryGetComponent(out AudioSource source)) return;
        float level = isMusic ? Music : Effects;
        source.volume = updateFrequently ? level : source.volume * level;
    }
}

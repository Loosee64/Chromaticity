using UnityEngine;

[CreateAssetMenu(fileName = "WorldGen", menuName = "Scriptable Objects/WorldGen")]
public class WorldGen : ScriptableObject
{
    public int numOctaves = 4;          // how many layers of noise you stack.
    public float lacunarity = 2;        // how much the frequency of noise increases each octave.
    public float persistence = .5f;     // how much the amplitude(strength) of noise decreases each octave.
    public float noiseScale = 1;        // overall scale(zoom) of your noise. (Also the frequency after / by 100)
    public float noiseWeight = 1;       // how strongly noise affects your final density.
    public float weightMultiplier = 1;  // used in the fancy weight logic inside the loop.
    public float mountianFrequency;
    public float mountianHeight;
}

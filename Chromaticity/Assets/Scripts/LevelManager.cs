using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public WorldGen defaultGen;
    public WorldGen customGen;

    [SerializeField] Slider octavesSlider;
    [SerializeField] Slider lacunaritySlider;
    [SerializeField] Slider persistenceSlider;
    [SerializeField] Slider noiseScaleSlider;
    [SerializeField] Slider noiseWeightSlider;
    [SerializeField] Slider weightMultSlider;
    [SerializeField] Slider mountainFreqSlider;
    [SerializeField] Slider mountainHeightSlider;

    public void DefaultGeneration()
    {
        //customGen = defaultGen;

        octavesSlider.value = defaultGen.numOctaves;
        lacunaritySlider.value = defaultGen.lacunarity;
        persistenceSlider.value = defaultGen.persistence;
        noiseScaleSlider.value = defaultGen.noiseScale;
        noiseWeightSlider.value = defaultGen.noiseWeight;
        weightMultSlider.value = defaultGen.weightMultiplier;
        mountainFreqSlider.value = defaultGen.mountianFrequency;
        mountainHeightSlider.value = defaultGen.mountianHeight;
    }

    public void CustomGeneration()
    {
        SceneManager.LoadScene("World Gen");
    }

    public void OnValChanged()
    {
        customGen.numOctaves = (int)octavesSlider.value;
        customGen.lacunarity = lacunaritySlider.value;
        customGen.persistence = persistenceSlider.value;
        customGen.noiseScale = noiseScaleSlider.value;
        customGen.noiseWeight = noiseWeightSlider.value;
        customGen.weightMultiplier = weightMultSlider.value;
        customGen.mountianFrequency = mountainFreqSlider.value;
        customGen.mountianHeight = mountainHeightSlider.value;
    }
}

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SZoneManager : MonoBehaviour
{
    public CardGenderDropHandler dropZoneMale;
    public CardGenderDropHandler dropZoneFemale;
    public TMP_Text pregnancyPossibilityText;

    public float chanceToGetPregnant = 0;

    void Start()
    {

    }

    void Update()
    {

    }

    public void UpdatePregnancyChance()
    {
        // Button aktivieren, wenn beide Drop-Zonen belegt sind
        if (dropZoneMale.currentCard != null && dropZoneFemale.currentCard != null && dropZoneFemale.currentCard.GetComponent<CardDragHandler>().character.incomingChild == null)
        {
            Character father = dropZoneMale.currentCard.GetComponent<CardDragHandler>().character;
            CardDragHandler motherHandler = dropZoneFemale.currentCard.GetComponent<CardDragHandler>();
            Character mother = motherHandler.character;

            float similarityFactor = CalculateDNASimilarity(father.dna, mother.dna); // Wert zwischen 0 und 1

            chanceToGetPregnant = Mathf.Lerp(0.05f, 0.95f, 1f - similarityFactor); // Unterschiedlich = 95%, Gleich = 5%

            Debug.Log($"DNA-Similarity: {similarityFactor * 100f:F1}% → Schwangerschaftschance: {chanceToGetPregnant * 100f:F1}%");
        }
        else
        {
            chanceToGetPregnant = 0;
        }

        pregnancyPossibilityText.text = "Pregnancy Possibility: " + (chanceToGetPregnant * 100f).ToString() + "%";
    }


    float CalculateDNASimilarity(DNA dna1, DNA dna2)
    {
        Dictionary<string, int> geneCounts1 = CountGenes(dna1);
        Dictionary<string, int> geneCounts2 = CountGenes(dna2);

        float totalSimilarity = 0f;

        foreach (string gene in geneCounts1.Keys)
        {
            if (geneCounts2.ContainsKey(gene))
            {
                totalSimilarity += Mathf.Min(geneCounts1[gene], geneCounts2[gene]);
            }
        }

        return Mathf.Clamp01(totalSimilarity / 100f); // Sicherheitsmaßnahme
    }

    Dictionary<string, int> CountGenes(DNA dna)
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();

        foreach (string gene in dna.genes)
        {
            if (!counts.ContainsKey(gene))
                counts[gene] = 0;

            counts[gene]++;
        }

        return counts;
    }
}

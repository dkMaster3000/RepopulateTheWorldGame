using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DNA
{
    public string[] genes = new string[100]; // Array mit 100 Genen

    // Konstruktor, um die DNA mit zufälligen Werten zu initialisieren
    public DNA(string gene)
    {
        for (int i = 0; i < genes.Length; i++)
        {
            genes[i] = gene;
        }
    }

    // Methode zur Generierung eines zufälligen Gens (als Beispiel)
    private string GenerateRandomGene()
    {
        string[] possibleGenes = { "A", "B", "C", "D", "E", "F", "G", "H" }; // Beispielwerte
        return possibleGenes[UnityEngine.Random.Range(0, possibleGenes.Length)];
    }

    // Methode zum Setzen eines spezifischen Gens
    public void SetGene(int index, string value)
    {
        if (index >= 0 && index < genes.Length)
        {
            genes[index] = value;
        }
        else
        {
            UnityEngine.Debug.LogWarning("Ungültiger Gen-Index!");
        }
    }

    // Methode zum Abrufen eines bestimmten Gens
    public string GetGene(int index)
    {
        if (index >= 0 && index < genes.Length)
        {
            return genes[index];
        }
        UnityEngine.Debug.LogWarning("Ungültiger Gen-Index!");
        return "";
    }

    public string FormatDNA()
    {
        Dictionary<string, int> geneCounts = new Dictionary<string, int>();

        // Zähle die Vorkommen jedes Gens
        foreach (string gene in genes)
        {
            if (geneCounts.ContainsKey(gene))
            {
                geneCounts[gene]++;
            }
            else
            {
                geneCounts[gene] = 1;
            }
        }

        // **Alphabetische Sortierung der Gene**
        List<string> sortedGenes = new List<string>(geneCounts.Keys);
        sortedGenes.Sort();

        // Erstelle den formatierten String
        string formattedDNA = "Genes:\n";

        foreach (string gene in sortedGenes)
        {
            float percentage = (geneCounts[gene] / 100f) * 100f; // Prozentberechnung
            formattedDNA += $"{gene} - {percentage}%\n";
        }

        return formattedDNA;
    }
}

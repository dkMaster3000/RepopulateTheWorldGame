using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System;

public class GameManager : MonoBehaviour
{
    public GameObject cardPrefab; // Prefab der Karte
    public Transform cardSpawnArea; // Bereich, wo die Karten gespawnt werden
    public TMP_Text yearNumber;
    public List<GameObject> allCards = new List<GameObject>(); // Liste aller Karten
    public List<GameObject> allBedZones = new List<GameObject>();

    private string[] maleNames = { "Lukas", "Max", "Felix", "Leon", "Tobias", "Jan", "Jonas", "Nico", "Marvin" };
    private string[] femaleNames = { "Emma", "Sophie", "Lena", "Mia", "Anna", "Laura", "Julia", "Sarah", "Marie" };

    private int currentYear = 0;

    private int mutationCounter = 1; // Zählt globale Mutationen

    public static GameManager Instance;

    public TMP_Text currentFoodText;
    public TMP_Text foodConsumtionText;
    private int agilityPoints = 100;

    public TMP_Text currentBrainPointsText;
    private int brainPoints = 0;

    public TMP_Text currentConstructionPointsText;
    private int constructionPoints = 0;

    public TMP_Text currentDevotionPointsText;
    private int devotionPoints = 0;

    private bool garantyPregnancy = false;
    private bool garantyMutation = false; 
    private bool garantyBirth = false; 

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }


    void Start()
    {
        yearNumber.text = currentYear.ToString();
        GenerateInitialCards();

        UpdateFoodUI();
        UpdateBrainUI();
        UpdateConstructionUI();
        UpdateDevotionnUI();
    }

    void GenerateInitialCards()
    {

        string[] possibleGenes = { "A", "B", "C", "D", "E", "F", "G", "H" }; // Beispielwerte
        string possibleGene = possibleGenes[UnityEngine.Random.Range(0, possibleGenes.Length)];


        GameObject maleCardOlaf = CreateCharacterCard("Olaf", 18, Gender.Male, "A");
        allCards.Add(maleCardOlaf);

        GameObject maleCardGunter = CreateCharacterCard("Gunter", 18, Gender.Male, "B");
        allCards.Add(maleCardGunter);

        GameObject femaleCardLargatha = CreateCharacterCard("Largatha", 18, Gender.Female, "C");
        allCards.Add(femaleCardLargatha);

        GameObject femaleCardYuki = CreateCharacterCard("Yuki", 18, Gender.Female, "D");
        allCards.Add(femaleCardYuki);
    }

    GameObject CreateCharacterCard(string name, int age, Gender gender, string gene = "G")
    {
        DNA newDNA = new DNA(gene);
        Character newCharacter = new Character(name, gender, age, newDNA);

        GameObject newCard = Instantiate(cardPrefab, cardSpawnArea);

        CardDragHandler cardHandler = newCard.GetComponent<CardDragHandler>();
        cardHandler.SetCharacter(newCharacter);

        newCard.transform.localPosition = FindAvailableSpot(cardSpawnArea.GetComponent<RectTransform>());

        return newCard;
    }

    GameObject CreateCharacterCard(string name, int age, Gender gender, DNA dna = null)
    {
        if (dna == null)
        {
            dna = new DNA("G"); // Falls keine DNA übergeben wurde, erstelle neue zufällige DNA
        }

        Character newCharacter = new Character(name, gender, age, dna);

        GameObject newCard = Instantiate(cardPrefab, cardSpawnArea);

        CardDragHandler cardHandler = newCard.GetComponent<CardDragHandler>();
        cardHandler.SetCharacter(newCharacter);

        newCard.transform.localPosition = FindAvailableSpot(cardSpawnArea.GetComponent<RectTransform>());

        return newCard;
    }

    GameObject CreateCharacterCard(Character character)
    {

        GameObject newCard = Instantiate(cardPrefab, cardSpawnArea);

        CardDragHandler cardHandler = newCard.GetComponent<CardDragHandler>();
        cardHandler.SetCharacter(character);

        newCard.transform.localPosition = FindAvailableSpot(cardSpawnArea.GetComponent<RectTransform>());

        return newCard;
    }

    public void OnSButtonPressed()
    {
        currentYear++;
        yearNumber.text = currentYear.ToString();

        agilityPoints -= allCards.Count;

        // Alle Charaktere um 1 Jahr altern lassen
        foreach (GameObject card in allCards)
        {
            CardDragHandler handler = card.GetComponent<CardDragHandler>();
            if (handler != null)
            {
                handler.character.AgeUp(); // Charakter altern lassen
                handler.UpdateUI(); // UI aktualisieren
            }
        }

        List<GameObject> cardsSnapshot = new List<GameObject>(allCards);

        // Kinder produzieren 
        foreach (GameObject card in cardsSnapshot)
        {
            CardDragHandler handler = card.GetComponent<CardDragHandler>();
            if (handler != null)
            {
                Character parent = handler.character;
                Character child = parent.incomingChild;
                if (child != null)
                {
                    // Check Fehlgeburt
                    if (UnityEngine.Random.value <= parent.miscarriageChance && !garantyBirth)
                    {
                        Debug.Log($"Fehlgeburt bei {parent.name} - Fehlegeburtchance war: {parent.miscarriageChance}");
                        parent.incomingChild = null;
                        parent.miscarriageChance = 0;
                        handler.UpdateUI();
                        return; // Schwangerschaft schlägt fehl
                    }

                    GameObject newCard = CreateCharacterCard(child);
                    allCards.Add(newCard);

                    parent.incomingChild = null;
                    parent.miscarriageChance = 0;
                    handler.UpdateUI();
                }
            }
        }

        foreach (GameObject bedZone in allBedZones)
        {
            SZoneManager bedZoneManager = bedZone.GetComponent<SZoneManager>();
            GameObject fatherGO = bedZoneManager.dropZoneMale.currentCard;
            GameObject motherGO = bedZoneManager.dropZoneFemale.currentCard;
            if (fatherGO != null 
                && motherGO != null 
                && motherGO.GetComponent<CardDragHandler>().character.incomingChild == null)
            {

                GenerateChild(fatherGO, motherGO, bedZoneManager.chanceToGetPregnant);
            }
        }
        garantyPregnancy = false;
        garantyMutation = false;
        garantyBirth = false;

        UpdateFoodUI();
    }

    //only througth union with male and female
    void GenerateChild(GameObject fatherGO, GameObject motherGO, float chanceToGetPregnant)
    {
        Character father = fatherGO.GetComponent<CardDragHandler>().character;
        CardDragHandler motherHandler = motherGO.GetComponent<CardDragHandler>();
        Character mother = motherHandler.character;

        float miscarriageChance = (1f - chanceToGetPregnant) / 2f;

        // 50% Chance, dass die Frau überhaupt schwanger wird
        if (UnityEngine.Random.value > chanceToGetPregnant && !garantyPregnancy)
        {
            Debug.Log("Nicht schwanger geworden");
            return; // Keine Schwangerschaft
        }

        // Zufällig männlich oder weiblich
        Gender newGender = UnityEngine.Random.value > 0.5f ? Gender.Male : Gender.Female;

        // Zufälliger Name je nach Geschlecht
        string newName = newGender == Gender.Male ? maleNames[UnityEngine.Random.Range(0, maleNames.Length)]
                                                  : femaleNames[UnityEngine.Random.Range(0, femaleNames.Length)];


        DNA childDNA = GenerateChildDNA(father.dna, mother.dna);

        Character newCharacter = new Character(newName, newGender, 0, childDNA); 

        mother.incomingChild = newCharacter;
        mother.miscarriageChance = miscarriageChance;
        motherHandler.UpdateUI();

    }

    DNA GenerateChildDNA(DNA fatherDNA, DNA motherDNA)
    {
        DNA childDNA = new DNA("X"); //Will be replaced

        // Random threshold between 30% and 70%
        float inheritanceThreshold = UnityEngine.Random.Range(0.3f, 0.7f);

        for (int i = 0; i < childDNA.genes.Length; i++)
        {
            // 50% vom Vater, 50% von der Mutter
            childDNA.genes[i] = UnityEngine.Random.value > inheritanceThreshold ? fatherDNA.genes[i] : motherDNA.genes[i];
        }

        // 10% Chance auf Mutation
        if (UnityEngine.Random.value < 0.1f || garantyMutation)
        {
            Debug.Log("Mutation aufgetreten!");

            HashSet<int> mutationIndexes = new HashSet<int>();

            // 10 zufällige Gene mutieren
            while (mutationIndexes.Count < 10)
            {
                int randomIndex = UnityEngine.Random.Range(0, childDNA.genes.Length);
                mutationIndexes.Add(randomIndex);
            }

            foreach (int index in mutationIndexes)
            {
                childDNA.genes[index] = "G" + mutationCounter; // Neue mutierte Gene
            }

            mutationCounter++; // Erhöhe globale Mutationsnummer
        }

        return childDNA;
    }


    Vector2 FindAvailableSpot(RectTransform dropZone)
    {
        float spacingX = 150f;  // Abstand zwischen Karten horizontal
        float spacingY = 200f;  // Abstand zwischen Karten vertikal
        int columns = Mathf.FloorToInt(dropZone.rect.width / spacingX); // Berechne Spaltenanzahl

        //  **Startpunkt korrigieren!**
        Vector2 startPosition = new Vector2(
            dropZone.rect.xMin + spacingX / 2, // Linke Begrenzung beachten
            dropZone.rect.yMax - spacingY / 2  // Obere Begrenzung beachten
        );

        for (int i = 0; i < 100; i++) // Maximal 100 Positionen testen
        {
            int row = i / columns;  // Bestimme die Reihe
            int col = i % columns;  // Bestimme die Spalte

            Vector2 potentialPosition = startPosition + new Vector2(col * spacingX, -row * spacingY);

            bool isOccupied = false;
            foreach (Transform child in dropZone)
            {
                if (Vector2.Distance(child.localPosition, potentialPosition) < spacingX * 0.8f)
                {
                    isOccupied = true;
                    break;
                }
            }

            if (!isOccupied)
            {
                return potentialPosition;
            }
        }

        return startPosition; // Falls kein Platz gefunden wurde, oben links spawnen
    }


    public void AddAgilityPoints(int amount)
    {
        agilityPoints += amount;
        UpdateFoodUI();
    }

    private void UpdateFoodUI()
    {
        currentFoodText.text = "Food: " + agilityPoints.ToString();
        foodConsumtionText.text = "-" + allCards.Count.ToString();
    }

    public void AddBrainPoints(int amount)
    {
        brainPoints += amount;
        UpdateBrainUI();
    }

    private void UpdateBrainUI()
    {
        currentBrainPointsText.text = brainPoints.ToString();
    }

    public void AddConstructionPoints(int amount)
    {
        constructionPoints += amount;
        UpdateConstructionUI();
    }

    private void UpdateConstructionUI()
    {
        currentConstructionPointsText.text = constructionPoints.ToString();
    }

    public void AddDevotionPoints(int amount)
    {
        devotionPoints += amount;
        UpdateDevotionnUI();
    }

    public bool UseDevotionPoints(int cost)
    {
        if (devotionPoints >= cost)
        {
            devotionPoints -= cost;
            UpdateDevotionnUI();
            return true;
        }
        return false;
    }

    private void UpdateDevotionnUI()
    {
        currentDevotionPointsText.text = devotionPoints.ToString();
    }

    public void MakeGarantyPregnancy()
    {
        garantyPregnancy = true;
    }

    public void MakeGarantyMutation()
    {
        garantyMutation = true;
    }

    public void MakeGarantyBirth()
    {
        garantyBirth = true;
    }
}

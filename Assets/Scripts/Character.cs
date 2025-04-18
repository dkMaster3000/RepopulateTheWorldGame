using System;

public enum Gender
{
    Male,
    Female
}

[Serializable]
public class Character
{
    public string name;
    public Gender gender;
    public int age;
    public DNA dna;

    // nur für female
    public Character incomingChild = null;
    public float miscarriageChance = 0;

    // Konstruktor für einfache Instanziierung
    public Character(string name, Gender gender, int age, DNA dna)
    {
        this.name = name;
        this.gender = gender;
        this.age = age;
        this.dna = dna;
    }

    // Setze die Charakterdaten
    public void SetCharacterData(string name, Gender gender, int age, DNA dna)
    {
        this.name = name;
        this.gender = gender;
        this.age = age;
        this.dna = dna;
    }

    // Gib die Charakterdaten zurück
    public (string name, Gender gender, int age, DNA dna) GetCharacterData()
    {
        return (this.name, this.gender, this.age, this.dna);
    }

    public void AgeUp()
    {
        age++;
    }

}

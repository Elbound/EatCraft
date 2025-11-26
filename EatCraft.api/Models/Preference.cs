public class Preference
{
    public Guid Id {get; set;}
    public PreferenceType Type {get; set;}
    public PreferenceGoals Goals {get; set;}
    public Guid UserId {get; set;}

    //cardinality
    public User? User { get; set;} 

}

public enum PreferenceType
{
    Dietary,
    Allergy,
    Cuisine,
    Vegetarian,
    Protein,
    Balanced
}

public enum PreferenceGoals
{
    WeightLoss,
    MuscleGain,
    Maintenance,
    GeneralHealth
}



namespace PetHealthHistory.Data;

public class Pet
{
    public int Id { get; set; }

    public string Name
    {
        get;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(Name));
            field = value;
        }
    }

    public DateOnly BirthDate
    {
        get;
        set
        {
            if (value == default || value > DateOnly.FromDateTime(DateTime.Now))
            {
                throw new ArgumentOutOfRangeException(nameof(BirthDate), "Birth date cannot be in the future or invalid.");
            }
            field = value;
        }
    }

    public string? Kind { get; set; }

    public PetType PetType { get; set; }

    public ICollection<Event> Events { get; set; } = [];

    public static readonly Dictionary<PetType, string[]> FunFactsByType = new()
    {
        [PetType.Cat] = ["Cats have 32 muscles in each ear.", "A cat has been mayor of a town in Alaska for 20 years.", "Cats can't taste sweetness.", "A group of cats is called a clowder.", "Cats spend 70% of their lives sleeping."],
        [PetType.Dog] = ["Dogs' noses are as unique as human fingerprints.", "A dog's sense of smell is 10,000 to 100,000 times stronger than a human's.", "Three dogs survived the sinking of the Titanic.", "Dogs have three eyelids.", "Basenji dogs don't bark, they yodel."],
        [PetType.Mouse] = ["Mice are very clean animals and groom themselves often.", "A mouse's tail can grow as long as its body.", "Mice can communicate with each other using ultrasound.", "They have very good hearing and a strong sense of smell.", "In the wild, mice are nocturnal."],
        [PetType.Hamster] = ["Hamsters are crepuscular, meaning they are most active during twilight.", "A hamster's teeth never stop growing.", "Hamsters can store up to half their body weight in food in their cheeks.", "The name 'hamster' comes from the German word 'hamstern', which means 'to hoard'.", "There are about 20 different species of hamsters."],
        [PetType.Snake] = ["Snakes don't have eyelids.", "Snakes smell with their tongues.", "There are over 3,000 different species of snakes.", "Some snakes can fly (well, glide through the air).", "Snakes are found on every continent except Antarctica."],
        [PetType.Horse] = ["Horses can sleep both lying down and standing up.", "A horse's eyes are the largest of any land mammal.", "Horses can't breathe through their mouths.", "A young male horse is called a colt, and a young female is a filly.", "Horses have 205 bones in their skeleton."],
        [PetType.Rabbit] = ["Rabbits' teeth never stop growing.", "A rabbit's ears can be rotated 270 degrees.", "When rabbits are happy, they do a 'binky' (jump and twist in the air).", "Rabbits have near 360-degree panoramic vision.", "Rabbits are not rodents; they are lagomorphs."],
        [PetType.Fish] = ["Goldfish can remember things for at least five months.", "Some fish can swim backwards.", "Fish don't have eyelids.", "Starfish are not actually fish.", "Sharks are the only fish that have eyelids."],
        [PetType.GuineaPig] = ["Guinea pigs are not from Guinea and they are not pigs.", "They sleep for only short periods at a time.", "A baby guinea pig can run when it is just a few hours old.", "They make a 'wheek-wheek' sound when they are excited.", "They need to eat Vitamin C every day."],
        [PetType.Spider] = ["Spiders are found on every continent except Antarctica.", "Most spiders have eight eyes, but some have none.", "Spider silk is stronger than steel of the same thickness.", "Not all spiders spin webs; some hunt their prey.", "Spiders are arachnids, not insects."]
    };

    public string? FunFact()
    {
        var facts = FunFactsByType[PetType];
        if (facts.Length == 0)
        {
            return null;
        }

        return facts[Random.Shared.Next(facts.Length)];
    }

    public Pet() { }

    public Pet(string name, DateOnly birthDate, string? kind)
    {
        Name = name;
        BirthDate = birthDate;
        Kind = kind;
    }
}

public enum PetType { Cat, Dog, Mouse, Hamster, Snake, Horse, Rabbit, Fish, GuineaPig, Spider }

public static class PetTypeExtensions
{
    public static string GetLabel(this PetType type) => type switch
    {
        PetType.GuineaPig => "Guinea Pig",
        _ => type.ToString()
    };
}

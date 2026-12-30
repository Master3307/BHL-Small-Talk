using System.Collections.Generic;

/// <summary>What people say about clothes, written like the rest of the game: short, friendly and a bit dry.</summary>
public static class Lines
{
    /// <summary>People with a line of their own, or who talk like others. The names are those of the game's list.</summary>
    public static readonly Dictionary<string, string> Groups = new Dictionary<string, string>
    {
        { "Eston Guard", "guard" }, { "Royal Guard", "guard" }, { "Other Guard", "guard" }, { "Random Guard", "guard" }, { "random guard", "guard" },
        { "cowardly guard", "guard" }, { "guard", "guard" }, { "headmaster's guard", "guard" }, { "donovan", "guard" },
        { "Cottage Chick", "folk" }, { "Informative lady", "folk" }, { "Eston Greeter", "folk" }, { "Bar guy", "folk" }, { "Eston Merchant Info Lady", "folk" },
        { "Eston Wandering guy", "folk" }, { "Eston Barkeep", "folk" }, { "Eston Crier", "folk" }, { "Capital Greeter", "folk" }, { "Barbarian informant", "folk" },
        { "villager", "folk" }, { "villager in castle", "folk" }, { "Bar folk", "folk" }, { "Eston Bard Trainer", "folk" }, { "STEWARD", "folk" },
        { "Cartel Bartender", "folk" }, { "Eston Merchant", "smith" }, { "Capital Smith", "smith" },
        { "Academy Student", "student" }, { "Student 2", "student" }, { "Student 3", "student" }, { "student", "student" }, { "rando student", "student" },
        { "Wizard Trainer", "student" }, { "Mage Tower Greeter", "student" }, { "Mage Lecture Hall Greeter", "student" }, { "Rasmus", "student" }
    };

    /// <summary>Clothes that count as the same.</summary>
    public static readonly Dictionary<string, string> Same = new Dictionary<string, string>
    {
        { "Brown Villager Clothes", "Villager Clothes" }, { "Blue Villager Clothes", "Villager Clothes" }, { "Red Villager Clothes", "Villager Clothes" },
        { "Black Mage's Cowl", "Crimson Mage's Cowl" }, { "Cowl of the Red Fang", "Cowl of the Black Fang" }
    };

    /// <summary>For each piece of clothing: a person or a group, and the line.</summary>
    public static readonly Dictionary<string, Dictionary<string, string>> All = new Dictionary<string, Dictionary<string, string>>
    {
        { "Villager Clothes", new Dictionary<string, string>
        {
            { "guard", "Careful out there, $s.  Those clothes won't stop so much as an angry goose." },
            { "smith", "You're going out there dressed like THAT?  Please, buy something.  I'm begging you." },
            { "student", "Is that what people wear outside of the academy?  It looks... comfortable." }
        } },
        { "Smithy's Apron", new Dictionary<string, string>
        {
            { "Capital Smith", "Nice apron.  If you're after my job, the forge gets hot and the customers get worse." },
            { "smith", "Now that's an apron!  You wouldn't happen to be looking for work, would you?" },
            { "guard", "Ah, a smith!  My sword's been squeaking lately.  Is it supposed to do that?" },
            { "folk", "Oh good, a smith.  I've got a pot at home with a hole in it, if you're not too busy." },
            { "student", "We're supposed to enchant swords next week.  Could you make me one that's hard to break?" }
        } },
        { "Shirt of Wealth", new Dictionary<string, string>
        {
            { "Cartel Bartender", "Fancy shirt.  In here, I'd button a cloak over that." },
            { "guard", "Dressed like that, you'd best stay off the forest road, $s." },
            { "smith", "What a wonderful shirt!  I mean... all of my prices just went up." },
            { "folk", "My, someone's doing well.  You couldn't spare a coin or two?  No?  Worth a try." }
        } },
        { "Blue Apprentice Wraps", new Dictionary<string, string>
        {
            { "Rasmus", "A new student?  Splendid!  You're late, but splendid!" },
            { "student", "Hey, another new one!  Don't eat anything in the dining hall that glows." },
            { "guard", "Another apprentice.  Whatever you do, please don't do it near the hay." },
            { "folk", "Are you from the academy?  Then maybe you can tell me why my cat is blue." }
        } },
        { "Bandit Clothes", new Dictionary<string, string>
        {
            { "Cartel Bartender", "You look like a regular already.  First drink's still not free." },
            { "guard", "Hold it.  You look exactly like someone I should be arresting." },
            { "smith", "Take whatever you wa... oh, it's you.  Don't scare me like that!" },
            { "folk", "I don't have any money!  Oh.  You're just dressed like that.  Why are you dressed like that?" }
        } },
        { "Bandit Leader's Coat", new Dictionary<string, string>
        {
            { "Cartel Bartender", "Didn't know you were coming in person, boss.  Your table's free.  It is now, anyway." },
            { "guard", "That coat's on a wanted poster.  I'll assume you took it from its owner, and I'll thank you for it." },
            { "folk", "I know that coat!  Please tell me that whoever wore it before doesn't need it anymore." }
        } },
        { "Rasmus' Robe", new Dictionary<string, string>
        {
            { "Rasmus", "What impeccable taste you have!  Although I could swear I had one more of those this morning." },
            { "student", "Good morning, instructor Ras... wait, you're not him." },
            { "guard", "Good day, instructor.  You're not going to explain the elements to me again, are you?" },
            { "folk", "That's a very... bright robe.  At least nobody will ever lose sight of you." }
        } },
        { "Crimson Mage's Cowl", new Dictionary<string, string>
        {
            { "student", "Whoa, where'd you get that cowl?  We only get the pointy hats." },
            { "guard", "Keep your hands where I can see them, mage.  And your fire, too." },
            { "folk", "You're not here to set anything on fire, are you?  The last one in a hood like that was." }
        } },
        { "Headmaster's Coat", new Dictionary<string, string>
        {
            { "Rasmus", "Headmaster!  I can explain the hole in the... oh.  Never mind.  What hole?" },
            { "headmaster's guard", "Headmaster?  But I thought you were... I haven't left this door for a moment, I swear!" },
            { "student", "I did my homework, headmaster!  A ghost ate it.  An actual ghost." },
            { "guard", "Headmaster!  We weren't told you were coming.  Nobody tells us anything." },
            { "folk", "Somehow I feel like I should be sitting up straight." }
        } },
        { "King's Regalia", new Dictionary<string, string>
        {
            { "STEWARD", "My liege!  You're... taller today.  And much healthier.  How wonderful." },
            { "guard", "Your Majesty!  I wasn't sleeping!  I was... guarding with my eyes closed." },
            { "smith", "For the King, everything's half off!  That was a joke.  Please don't take my head." },
            { "student", "Is that a real crown?  Can it do anything, or does it just sit there?" },
            { "folk", "Your Majesty!  I thought you'd be older.  And ill.  And not out here talking to me." }
        } },
        { "Queen's Regalia", new Dictionary<string, string>
        {
            { "STEWARD", "I've served here for thirty years, and nobody told me we have a queen.  Welcome home, Your Majesty." },
            { "guard", "Your Majesty!  Wait, since when do we have a queen?  Nobody tells us anything." },
            { "smith", "Mind the hem, Your Majesty.  I haven't swept in here since spring." },
            { "student", "You look amazing!  How do you fight in that?  Do you just tell the monsters to stop?" },
            { "folk", "What a gown!  I'd curtsy, but my knees aren't what they used to be." }
        } },
        { "Cowl of the Black Fang", new Dictionary<string, string>
        {
            { "Eliza in Town", "That hood isn't a costume, stranger.  Wear it well, or not at all." },
            { "guard", "Did you just... how long have you been standing there?" },
            { "smith", "I didn't see you come in.  Nobody ever sees you people come in." },
            { "folk", "I haven't seen anything, I don't know anything, and I was never here." }
        } },
        { "Shroud of the Coven", new Dictionary<string, string>
        {
            { "Wynter", "Oh my, that shroud suits you, dear.  You wouldn't happen to own a cauldron?" },
            { "guard", "You're not a witch, are you?  I have to ask.  There's a form." },
            { "folk", "Please don't turn me into anything.  If you have to, something with wings would be nice." }
        } }
    };
}

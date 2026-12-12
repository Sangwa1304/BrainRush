using BrainRush.Models;

namespace BrainRush.Services;

public sealed class GameService
{
    private readonly Random _random = new();

    private static readonly List<Question> Bank =
    [
        new() { Mode="Quiz express", Text="Quelle est la capitale du Japon ?", Choices=["Séoul","Tokyo","Pékin","Bangkok"], Answer="Tokyo", Explanation="Tokyo est la capitale du Japon." },
        new() { Mode="Quiz express", Text="Combien de côtés possède un hexagone ?", Choices=["5","6","7","8"], Answer="6", Explanation="Un hexagone possède six côtés." },
        new() { Mode="Quiz express", Text="Quelle planète est surnommée la planète rouge ?", Choices=["Vénus","Mars","Jupiter","Mercure"], Answer="Mars", Explanation="La poussière riche en oxyde de fer donne sa couleur à Mars." },
        new() { Mode="Quiz express", Text="Quel océan est le plus vaste ?", Choices=["Atlantique","Indien","Pacifique","Arctique"], Answer="Pacifique", Explanation="Le Pacifique est le plus grand océan terrestre." },
        new() { Mode="Quiz express", Text="Combien font 9 × 8 ?", Choices=["64","72","81","80"], Answer="72", Explanation="Neuf fois huit font soixante-douze." },
        new() { Mode="Casse-tête", Text="Quel nombre complète la suite : 2, 4, 8, 16, ... ?", Choices=["20","24","32","36"], Answer="32", Explanation="Chaque nombre est multiplié par deux." },
        new() { Mode="Casse-tête", Text="Un père a 4 filles. Chaque fille a un frère. Combien d'enfants ?", Choices=["4","5","8","9"], Answer="5", Explanation="Les quatre filles partagent le même frère." },
        new() { Mode="Casse-tête", Text="Quel nombre manque : 1, 1, 2, 3, 5, ... ?", Choices=["6","7","8","10"], Answer="8", Explanation="Chaque terme est la somme des deux précédents." },
        new() { Mode="Calcul éclair", Text="Combien font 17 + 25 ?", Choices=["40","41","42","43"], Answer="42", Explanation="17 + 25 = 42." },
        new() { Mode="Calcul éclair", Text="Combien font 12 × 6 ?", Choices=["62","68","72","76"], Answer="72", Explanation="12 × 6 = 72." },
        new() { Mode="Calcul éclair", Text="Combien font 100 − 37 ?", Choices=["53","63","67","73"], Answer="63", Explanation="100 − 37 = 63." },
        new() { Mode="Mots mélangés", Text="Remets les lettres dans l'ordre : V I R E L", Choices=["LIVRE","VIRÉL","RIVEL","VILER"], Answer="LIVRE", Explanation="Les lettres forment le mot LIVRE." },
        new() { Mode="Mots mélangés", Text="Quel mot peut-on former avec : C H A T ?", Choices=["CHUT","CHAT","TACHE","HÂTE"], Answer="CHAT", Explanation="Les lettres forment le mot CHAT." },
        new() { Mode="Mots mélangés", Text="Quel mot est un fruit ?", Choices=["Carotte","Pomme","Laitue","Oignon"], Answer="Pomme", Explanation="La pomme est un fruit." }
    ];

    public IReadOnlyList<Question> GetQuestions(string mode, int count = 10)
    {
        var pool = Bank.Where(q => q.Mode == mode).OrderBy(_ => _random.Next()).ToList();
        if (pool.Count == 0)
            pool = Bank.Where(q => q.Mode == "Quiz express").OrderBy(_ => _random.Next()).ToList();
        return pool.Take(Math.Min(count, pool.Count)).ToList();
    }
}
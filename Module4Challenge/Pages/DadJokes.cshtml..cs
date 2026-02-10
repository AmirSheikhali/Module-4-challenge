using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Module4Challenge.Pages
{
    public class DadJokesModle : PageModel
    {
        private readonly string [] AllDadJokes = new string[]
        {
            "What do you call cheese that isnt yours? Nacho Cheese",

            "What do you call an angry carrot? A steamed veggie",

            "Where do polar bears keep their money? In a snowbank.",

            "How do you make an egg roll? You push it",

            "Why do cows wear bells? Because their horns dont work.",

            "Why did the scarecrow win an award? Because he was outstanding in his field!",

            "I only know 25 letters of the alphabet. I don't know y.",

            "Why can't you hear a pterodactyl go to the bathroom? Because the 'P' is silent!",

            "What do you call fake spaghetti? An impasta.",

            "I would tell you a joke about construction, but I'm still working on it.",

            "Why did the math book look sad? Because it had too many problems.",

            "Why did the bicycle fall over? Because it was two-tired.",
        };
    public List<string> CurrentJoke {get; set;} = new List<string?();

    public int JokesToDisplay {get; set;} = 2;

    private static Random rnd = new Random ();

    public void OnGet ()
    {
        CurrentJoke = GetRandomJoke();
    }
    public void OnPost ()
    {
         CurrentJoke = GetRandomJoke();

    }
    private List <string> GetRandomJoke()
    {
        List <string> Jokes = new List<string>();
        while (Jokes.Count < JokesToDisplay)
        {
            string joke = AllDadJokes [rnd.Next(AllDadJokes.Length)];
            if (!Jokes.Contains (joke))
                jokes.Add(joke)

        }
        return Jokes;
    }

    }
}

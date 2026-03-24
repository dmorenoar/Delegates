using Delegates;
using System.Security.Cryptography.X509Certificates;
using static Delegates.Utils;

public class Program
{
    //Un delegate és una variable que guarda un mètode. És una manera de tractar mètodes com a dades.
    //En aquest cas, el delegate StrToInt és un tipus que representa qualsevol mètode que tingui una signatura que accepti un string i retorni un int.
    
    

    public static void Main()
    {
        //Un delegate converteix mètodes en variables.
        //Això permet passar mètodes com a arguments, emmagatzemar-los en estructures de dades,
        //o fins i tot retornar-los des d'altres mètodes.

        StrToInt firstAction = Utils.ConvertToInt; //Guardem funcions en variables. En aquest cas, firstAction és una variable que apunta al mètode ConvertToInt de la classe Utils.
        StrToInt secondAction = Utils.GetStringLength; //Guardem funcions en variables. En aquest cas, secondAction és una variable que apunta al mètode GetStringLength de la classe Utils.

        /*Conceptes importants: No estem cridant els mètodes ConvertToInt o GetStringLength directament,
        sinó que estem cridant a la variable que conté el mètode.*/
        Console.WriteLine($"Suma -> {firstAction("10") + 2}");
        Console.WriteLine($"Total length -> {secondAction("Hola")}");

        /*Per què és potent?
         * Permet canviar el comportament en temps d'execució
         * Passar funcions com a paràmetres
         * Fer codi flexible i reutilitzable
         * */

        //Li passo què ha de fer com a paràmetre
        Console.WriteLine($"Suma -> {Utils.Process("20", firstAction) + 2}");
        Console.WriteLine($"Total length -> {Utils.Process("Hola", secondAction)}");

        Console.WriteLine("Mètodes anònims");
        //Els 3 mètodes anteriors són equivalents,
        //fan exactament el mateix, però estan escrits de maneres diferents.
        //Això mostra la flexibilitat dels delegates per permetre diferents estils de programació.

        //Métode normal
        StrToInt normalAction = GetStringLength;

        //Mètode ànonim (crea una funció (sense nom) i guarda la referència a aquesta funció en una variable)
        StrToInt anonymousAction = delegate (string s) { return s.Length; };

        //Mètode lambda (crea una funció (sense nom) i guarda la referència a aquesta funció en una variable)
        StrToInt lambaAction = s => s.Length;


        //Tipus de delegates

        //Single cast: només crida un mètode.
        //En aquest cas, firstAction i secondAction són delegates de single cast perquè només apunten a un mètode cada un.

        //Multicast: pot cridar a múltiples mètodes. Quan s'executa, crida a tots els mètodes associats al delegate.
        //Un trigger -> múltiples accions
        /*Exemples en un videojoc:
            OnPlayerDamaged onDamaged;

            onDamaged += ShowDamageText; 
            onDamaged += PlayHitSound;
            onDamaged += ReduceHealth;

            GameEvent OnGameStart;

            OnGameStart += InitUI;
            OnGameStart += SpawnPlayer;
            OnGameStart += PlayMusic;
         */

        //Forma llarga
        DisplaySomething displayEvenOrOddLongWay = ShowEvenOrOdd;

        displayEvenOrOddLongWay(10);

        //Forma curta
        Console.WriteLine("\nMulticast");
        DisplaySomething displayEvenOrOddShortWay = x => Console.WriteLine(x % 2 == 0 ? "even" : "odd");
        DisplaySomething displayBinary = x => Console.WriteLine(Convert.ToString(x, 2));
        DisplaySomething displayNAsteriks = x => Console.WriteLine(new string('*', x));

        Console.WriteLine("\nMulticast Option 1");
        displayEvenOrOddShortWay(10);
        displayBinary(10);
        displayNAsteriks(10);

        DisplaySomething multiCastOne = displayEvenOrOddShortWay + displayBinary + displayNAsteriks;

        Console.WriteLine("\nMulticast Option 2");
        DisplaySomething multiCastTwo = displayBinary + displayNAsteriks;

        multiCastTwo(2);


        //Delegats genèrics de .NET: Func, Action i Predicate
        //.NET ja té delegates genèrics predefinits que cobreixen la majoria de casos d'ús comuns,
        //com Func, Action i Predicate. Aquests delegates són molt útils perquè permeten treballar
        //amb mètodes de manera flexible sense haver de definir nous delegates cada vegada.

        //Action: representa un mètode que no retorna cap valor (void) i pot acceptar paràmetres.
        //<T>: tipus del paràmetre d'entrada. Si hi ha més d'un paràmetre, es poden utilitzar múltiples tipus genèrics (Action<T1, T2, ...>).
        //Action<Player> damage = p => p.Health -= 10;
        Action<int> showEvenOrOdd = x => Console.WriteLine(x % 2 == 0 ? "even" : "odd");

        showEvenOrOdd(10);

        Action<int, string> showData = (x,s) => Console.WriteLine($"Number: {x}, String: {s}");

        showData(10, "Hello");

        //Func: representa un mètode que retorna un valor i pot acceptar paràmetres.
        //S'utilitza quan volem transformar dades o obtenir un resultat a partir d'uns paràmetres d'entrada.
        //L'últim tipus genèric de Func és el tipus de retorn, i els altres són els tipus dels paràmetres d'entrada.
        //Func<Player, int> getScore = p => p.Level * 100;
        Func<string, int> getStringLength = x => x.Length;

        Console.WriteLine($"Hello té {getStringLength("Hello")} caràcteres");

        //Predicate: representa un mètode que retorna un valor boolean i accepta un paràmetre.
        //S’utilitza quan és necessari determinar si l'argument compleix la condició del delegate. 
        //Predicate<Player> isAlive = p => p.Health > 0;
        Predicate<int> isEven = x => x % 2 == 0;

        Console.WriteLine($"El 10 is even? {isEven(10)}");

        //Delegats genèrics amb mètodes.
        Console.WriteLine("\n");
        Console.WriteLine("\nDelegats genèrics amb mètodes");
        Console.WriteLine("\n");

        Console.WriteLine("Exemple amb Action");
        DefeatEnemy("Orc", type => Console.WriteLine($"Has derrotat un {type}"));
        DefeatEnemy("Dragon", type => Console.WriteLine($"Boss {type}"));
        DefeatEnemy("Dragon", type => ShowKillMonsterMessage(type));

        Console.WriteLine("\n");
        Console.WriteLine("Exemple amb Func");
        Console.WriteLine($"Punt al matar un Orc: {CalculateScore("Orc", GetScoreByEnemy)}");
        Console.WriteLine($"Punt al matar un Bat: {CalculateScore("Bat", enemy => enemy.Length * 10)}");

        Console.WriteLine("\n");
        Console.WriteLine("Exemple amb Predicate");
        int itemPrice = 150;
        Console.WriteLine($"Puc comprar la daga? {CheckBuyItem(100, coins => HasEnoughCoins(coins, itemPrice))}");
        
        Console.WriteLine($"Puc comprar la daga? {CheckBuyItem(100, coins => coins >= itemPrice)}");

        CheckBuyItem(100, coins => coins >= 50);   // daga
        CheckBuyItem(100, coins => coins >= 200);  // espasa
        CheckBuyItem(100, coins => coins >= 500);  // armadura

        CheckBuyItem(100, coins => coins >= 150);
        CheckBuyItem(100, coins => coins % 2 == 0); // regla rara
        CheckBuyItem(100, coins => coins > Random.Shared.Next(50, 200));

        /*Regla d'or: Si no canviaràs el comportament, no necessites un delegate.*/

    }

    public static bool CheckBuyItem(int totalCoins, Predicate<int> hasEnoughCoins) => hasEnoughCoins(totalCoins);

    public static bool HasEnoughCoins(int totalCoins, int itemPrice) => totalCoins >= itemPrice;
        
    public static int CalculateScore(string enemy, Func<string, int> getScore) => getScore(enemy);

    public static int GetScoreByEnemy(string enemy)
    {
        if(enemy == "Orc") return 100;
        if(enemy == "Dragon") return 500;
        return 0;
    }


    public static void ShowKillMonsterMessage(string enemy)
    {
        Console.WriteLine($"You killed the {enemy}");
    }

    public static void DefeatEnemy(string enemy, Action<string> action)
    {
        action(enemy);
    }

    public static void DefeatEnemyOldWay(string enemy)
    {
        Console.WriteLine(enemy);
    }


    public static int GetStringLength(string s)
    {
        return s.Length;
    }

    //Forma llarga
    public static void ShowEvenOrOdd(int x)
    {
        if (x % 2 == 0)
            Console.WriteLine("even");
        else
            Console.WriteLine("odd");
    }

    
}
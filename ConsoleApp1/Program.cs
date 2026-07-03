using System.Reflection.Metadata;

string actualUsername = "Balázs";
string actualPassword = "Alma";
bool appRunning = true;
DateTime lastLoginTime = DateTime.MinValue;

while (appRunning)
{
    Console.Clear();
    Console.WriteLine("Üdvözlünk újra! Kérjük, jelentkezz be lent. Ha új vagy, hozz létre egy fiókot!");
    Console.WriteLine("Van már fiókod? (igen vagy nem)");
    string hasAccount = (Console.ReadLine() ?? string.Empty).ToLower();
    
    if (hasAccount == "nem")
    {
        Console.Write("Kérjük, add meg a felhasználóneved: ");
        actualUsername = Console.ReadLine() ?? string.Empty;
        Console.Write("Kérjük, add meg a jelszavad: ");
        actualPassword = Console.ReadLine() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(actualUsername) || string.IsNullOrWhiteSpace(actualPassword))
        {
            Console.WriteLine("A felhasználónév és a jelszó nem lehet üres. Kérjük, próbáld újra.");
            Console.WriteLine("Nyomj Entert a folytatáshoz...");
            Console.ReadLine();
            continue;
        }

        if (actualPassword.Length < 6)
        {
            Console.WriteLine("A jelszónak legalább 6 karakter hosszúnak kell lennie. Kérjük, próbáld újra.");
            Console.WriteLine("Nyomj Entert a folytatáshoz...");
            Console.ReadLine();
            continue;
        }
        Console.WriteLine("A fiók sikeresen létrejött! Kérjük, jelentkezz be az új adataiddal.");
        Console.WriteLine("Nyomj Entert a folytatáshoz...");
        Console.ReadLine();
    }

    if (hasAccount != "igen" && hasAccount != "nem")
    {
        Console.WriteLine("Érvénytelen bemenet. Kérjük, írj 'igen'-t vagy 'nem'-et.");
        Console.WriteLine("Nyomj Entert a folytatáshoz...");
        Console.ReadLine();
        continue;
    }
    Console.Clear();
    Console.Write("Felhasználónév: ");
    string userProvidedName = Console.ReadLine() ?? string.Empty;
    Console.Write("Jelszó: ");
    string userProvidedPassword = Console.ReadLine() ?? string.Empty;

    if (!LoginAttempts(userProvidedName, userProvidedPassword, actualUsername, actualPassword, out lastLoginTime))
    {
        appRunning = false;
        continue;
    }

    bool stayInMenu = true;
    while (stayInMenu)
    {
        (bool keepShowingMenu, bool exitApplication) = adminMenu(ref actualUsername, ref actualPassword, lastLoginTime);
        stayInMenu = keepShowingMenu;
        if (exitApplication)
        {
            appRunning = false;
        }
    }
}

static bool LoginAttempts(string userProvidedName, string userProvidedPassword, string actualUsername, string actualPassword, out DateTime lastLoginTime)
{
    int attempts = 0;
    while (attempts < 3)
    {
        if (userProvidedName == actualUsername && userProvidedPassword == actualPassword)
        {
            lastLoginTime = DateTime.Now;
            Console.WriteLine("Sikeres bejelentkezés! Üdvözlünk újra, " + actualUsername + "!");
            return true;
        }

        else
        {
            Console.WriteLine("A bejelentkezés sikertelen volt! Kérjük, ellenőrizd a felhasználóneved és jelszavad, majd próbáld újra!");
            attempts++;

            if (attempts < 3)
            {
                Console.Write("Felhasználónév: ");
                userProvidedName = Console.ReadLine() ?? string.Empty;
                Console.Write("Jelszó: ");
                userProvidedPassword = Console.ReadLine() ?? string.Empty;
            }
            if (attempts == 3)
            {
                Console.WriteLine("Túl sok sikertelen próbálkozás! Kérjük, próbáld újra később.");
            }
            
        }
    }
    lastLoginTime = DateTime.MinValue;
    return false;
}

static (bool keepShowingMenu, bool exitApplication) adminMenu(ref string actualUserName, ref string actualPassword, DateTime lastLoginTime)
{
    Console.Clear();
    Console.WriteLine("Válassz egy opciót");
    Console.WriteLine("1) Jelszó megváltoztatása");
    Console.WriteLine("2) Felhasználónév megváltoztatása");
    Console.WriteLine("3) Fiók adatai");
    Console.WriteLine("4) Üzenet kódoló");
    Console.WriteLine("5) Jelszógenerátor");
    Console.WriteLine("6) Jelszóellenőrző");
    Console.WriteLine("7) Időzóna átváltó");
    Console.WriteLine("8) Számkitalálós játék");
    Console.WriteLine("9) Reakcióidő játék");
    Console.WriteLine("10) Megfordító");
    Console.WriteLine("11) Kijelentkezés");
    Console.WriteLine("12) Kilépés");

    string? userChoice = Console.ReadLine() ?? string.Empty;

    if (userChoice == "1")
    {
        changePassword(ref actualPassword);
        return (true, false);
    }
    else if (userChoice == "2")
    {
        changeUserName(ref actualUserName);
        return (true, false);
    }
    else if (userChoice == "3")
    {
        accountInfo(actualUserName, actualPassword, lastLoginTime);
        return (true, false);
    }

    else if (userChoice == "4")
    {
        MessageEncoder();
        return (true, false);
    }

    else if (userChoice == "5")
    {
        PasswordGenerator();
        return (true, false);
    }

    else if (userChoice == "6")
    {
        PasswordChecker();
        return (true, false);
    }
    else if (userChoice == "7")
    {
        TimezoneConverter();
        return (true, false);
    }

    else if (userChoice == "8")
    {
        NumberGuessingGame();
        return (true, false);
    }
    else if (userChoice == "9")
    {
        ReactionTimeGame();
        return (true, false);
    }
    else if (userChoice == "10")
    {
        Reverser();
        return (true, false);
    }
    else if (userChoice == "11")
    {
        LogOut();
        return (false, false);
    }
    else if (userChoice == "12")
    {
        return (false, true);
    }

    Console.WriteLine("Érvénytelen opció.");
    Console.WriteLine("Nyomj Entert a folytatáshoz...");
    Console.ReadLine();
    return (true, false);
}

static void NumberGuessingGame()
{
    Random numberGenerator = new Random();
    int numberToGuess = numberGenerator.Next(1, 101);
    int userGuess = 0;
    int attempts = 0;
    int minPossible = 1;
    int maxPossible = 100;

    Console.WriteLine("Gondoltam egy számra 1 és 100 között.");
    while (userGuess != numberToGuess)
    {
        Console.Write($"Add meg a tippedet ({minPossible}-{maxPossible}): ");
        string input = Console.ReadLine() ?? string.Empty;

        if (!int.TryParse(input, out userGuess) || userGuess < 1 || userGuess > 100)
        {
            Console.WriteLine("Érvénytelen bemenet. Kérjük, adj meg egy számot 1 és 100 között.");
            continue;
        }

        attempts++;

        if (userGuess < numberToGuess)
        {
            Console.WriteLine("Túl alacsony! Próbáld újra.");
            minPossible = userGuess + 1;
        }
        else if (userGuess > numberToGuess)
        {
            Console.WriteLine("Túl magas! Próbáld újra.");
            maxPossible = userGuess - 1;
        }
        else
            Console.WriteLine($"Gratulálok! {attempts} próbálkozásból kitaláltad a számot.");
    }

    Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
    Console.ReadLine();
}

static void Reverser()
{
    Console.WriteLine("Add meg, mit szeretnél megfordítani:");
    string reverseInput = Console.ReadLine() ?? string.Empty;
    char[] charArray = reverseInput.ToCharArray();
    Array.Reverse(charArray);
    string reversedString = new string(charArray);
    Console.WriteLine("Megfordított szöveg: " + reversedString);
    Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
    Console.ReadLine();
}

static void changePassword(ref string actualPassword)
{
    Console.Write("Add meg a jelenlegi jelszavad: ");
    string currentPassword = Console.ReadLine() ?? string.Empty;
    if (currentPassword == actualPassword)
    {
        Console.Write("Add meg az új jelszavad: ");
        string newPassword = Console.ReadLine() ?? string.Empty;
        actualPassword = newPassword;
        Console.WriteLine("A jelszó sikeresen megváltozott!");
        Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
        Console.ReadLine();
    }

    else
    {
        Console.WriteLine("Helytelen jelszó, kérjük próbáld újra!");
        Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
        Console.ReadLine();
    }
}

static void changeUserName(ref string actualUserName)
{
    Console.Write("Add meg a jelenlegi felhasználóneved: ");
    string currentUserNameInput = Console.ReadLine() ?? string.Empty;
    if (currentUserNameInput == actualUserName)
    {
        Console.Write("Add meg az új felhasználóneved: ");
        string newUserName = Console.ReadLine() ?? string.Empty;
        actualUserName = newUserName;
        Console.WriteLine("A felhasználónév sikeresen megváltozott!");
        Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
        Console.ReadLine();
    }

    else
    {
        Console.WriteLine("Helytelen felhasználónév, kérjük próbáld újra!");
        Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
        Console.ReadLine();
    }
}

static void accountInfo(string actualUserName, string actual, DateTime lastLoginTime)
{
    Console.WriteLine($"Felhasználónév: {actualUserName}");
    Console.WriteLine($"Jelszó: {actual}");
    Console.WriteLine("Ha ezeket módosítani szeretnéd, megteheted a menü megfelelő opcióinak kiválasztásával!");
    Console.WriteLine("Legutóbbi bejelentkezés ideje: " + lastLoginTime);
    Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
    Console.ReadLine();
}

static void LogOut()
{
    Console.WriteLine("Kijelentkeztél.");
    Console.WriteLine("Nyomj Entert a bejelentkezési képernyőhöz való visszatéréshez...");
    Console.ReadLine();
}

static void MessageEncoder()
{
    Console.Clear();
    Console.WriteLine("Szeretnél egy üzenetet kódolni vagy dekódolni?");
    string choice = (Console.ReadLine() ?? string.Empty).ToLower();

    if (choice == "kódol")
    {
        Console.WriteLine("Add meg a kódolandó üzenetet: ");
        string message = Console.ReadLine() ?? string.Empty;
        string encodedMessage = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(message));
        Console.WriteLine($"Kódolt üzenet: {encodedMessage}");
        Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
        Console.ReadLine();
        
    }

    else if (choice == "dekódol")
    {
        Console.WriteLine("Add meg a dekódolandó üzenetet: ");
        string encodedMessage = Console.ReadLine() ?? string.Empty;
        try
        {
            string decodedMessage = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(encodedMessage));
            Console.WriteLine($"Dekódolt üzenet: {decodedMessage}");
            Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
            Console.ReadLine();
        }
        catch (FormatException)
        {
            Console.WriteLine("Érvénytelen Base64 szöveg. Kérjük, ellenőrizd, hogy a bemenet helyesen van-e formázva.");
            Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
            Console.ReadLine();
        }
    }

    else
    {
        Console.WriteLine("Érvénytelen választás. Kérjük, írd be, hogy 'kódol' vagy 'dekódol'.");
        Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
        Console.ReadLine();
    }
}

// Timezone converter method is currently not working, it will be commented out until it is not fixed. 

static void TimezoneConverter()
{
    Console.WriteLine("Az időzóna átváltó jelenleg nem elérhető. Kérjük, nézz vissza később.");
    Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
    Console.ReadLine();
    /*
    Console.Clear();
    Console.WriteLine("Add meg az átváltandó időt (HH:mm formátumban): ");
    string timeInput = Console.ReadLine() ?? string.Empty;

    Console.WriteLine("Add meg a forrás időzónát (pl. 'Eastern Standard Time'): ");
    string sourceTimezone = Console.ReadLine() ?? string.Empty;

    Console.WriteLine("Add meg a cél időzónát (pl. 'Pacific Standard Time'): ");
    string targetTimezone = Console.ReadLine() ?? string.Empty;

    try
    {
        DateTime time = DateTime.ParseExact(timeInput, "HH:mm", null);
        TimeZoneInfo sourceTimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(sourceTimezone);
        TimeZoneInfo targetTimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(targetTimezone);

        DateTime sourceTime = TimeZoneInfo.ConvertTime(time, sourceTimeZoneInfo);
        DateTime targetTime = TimeZoneInfo.ConvertTime(sourceTime, targetTimeZoneInfo);

        Console.WriteLine($"A(z) {timeInput} idő {sourceTimezone} időzónában {targetTime:HH:mm} a(z) {targetTimezone} időzónában.");
    }
    catch (FormatException)
    {
        Console.WriteLine("Érvénytelen időformátum. Kérjük, add meg az időt HH:mm formátumban.");
    }
    catch (TimeZoneNotFoundException)
    {
        Console.WriteLine("Az egyik vagy mindkét megadott időzóna nem található. Kérjük, ellenőrizd a bemenetet, és próbáld újra.");
    }
    catch (InvalidTimeZoneException)
    {
        Console.WriteLine("Az egyik vagy mindkét megadott időzóna érvénytelen. Kérjük, ellenőrizd a bemenetet, és próbáld újra.");
    }

    
    Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
    Console.ReadLine();
    */
}

static void ReactionTimeGame()
{
    Console.Clear();
    Console.WriteLine("Üdvözlünk a Reakcióidő játékban!");
    Console.WriteLine("Nyomj Entert az indításhoz...");
    Console.ReadLine();
    Random rand = new Random();
    int waitTime = rand.Next(2000, 5000);

    Console.WriteLine("Várj a jelzésre...");

    // Start reading input immediately so an early Enter can be detected
    // without Console.KeyAvailable (which can throw in some environments).
    var inputTask = Task.Run(() => Console.ReadLine());

    if (inputTask.Wait(waitTime))
    {
        Console.WriteLine("Hé, korán elrajtoltál! Kérjük, próbáld újra, és várd meg a felszólítást, mielőtt Entert nyomsz.");
        Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
        Console.ReadLine();
        return;
    }

    Console.WriteLine("Nyomj Entert most!");
    DateTime startTime = DateTime.Now;
    inputTask.Wait();
    DateTime endTime = DateTime.Now;
    TimeSpan reactionTime = endTime - startTime;
    Console.WriteLine($"A reakcióidőd: {reactionTime.TotalMilliseconds} ezredmásodperc volt.");

    if (reactionTime.TotalMilliseconds < 200)
    {
        Console.WriteLine("Wow! Ez lenyűgöző! Villámgyors reflexeid vannak!");
    }

    else if (reactionTime.TotalMilliseconds < 300)
    {
        Console.WriteLine("Szép munka! Átlag feletti a reakcióidőd!");
    }

    else if (reactionTime.TotalMilliseconds < 400)
    {
        Console.WriteLine("Nem rossz! Átlagos a reakcióidőd!");
    }

    else if (reactionTime.TotalMilliseconds == 394.949)
    {
        Console.WriteLine("Ugyanolyan a reakcióidőnk! Micsoda véletlen!");
    }

    else
    {
        Console.WriteLine("Érdemes lenne dolgoznod a reakcióidődön. Gyakorolj tovább!");
    }

    Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
    Console.ReadLine();
}

static void PasswordGenerator()
{
    Console.Clear();
    Console.WriteLine("Üdvözlünk a Jelszógenerátorban!");
    Console.WriteLine("Add meg a kívánt jelszóhosszt (minimum 6 karakter): ");
    int desiredLength;
    while (!int.TryParse(Console.ReadLine() ?? string.Empty, out desiredLength) || desiredLength < 6)
    {
        Console.WriteLine("Érvénytelen bemenet. Kérjük, adj meg egy 6-nál nagyobb vagy azzal egyenlő számot.");
    }

    const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*()";
    Random rand = new Random();
    char[] password = new char[desiredLength];
    for (int i = 0; i < desiredLength; i++)
    {
        password[i] = validChars[rand.Next(validChars.Length)];
    }

    Console.WriteLine($"Generált jelszó: {new string(password)}");
    Console.WriteLine("Nyomj Entert a menübe való visszatéréshez...");
    Console.ReadLine();
}

static void PasswordChecker()
{
    int points = 0;

Console.WriteLine("Üdvözlünk Balázs jelszóellenőrzőjében!");
Console.Write("Kérjük, add meg a jelszavad: ");
string userPassword = Console.ReadLine() ?? string.Empty;

if (userPassword.Length == 0)
{
    Console.Write("Kérjük, adj meg egy érvényes jelszót, és próbáld újra.");
    return;
}
else if (userPassword.Length < 5)
{
    Console.WriteLine("A jelszavad túl rövid!");
}
else 
{
    Console.WriteLine("A jelszavad megfelelő hosszúságú.");
    points++;
}

{
if (hasNumber(userPassword))
points++;
}

{
if (hasCapital(userPassword))
points++;
}

{
if (hasLowerCase(userPassword))
points++;
}

{
if (hasSpecialCharacter(userPassword))
points++;
}

if (points == 5)
{
    Console.WriteLine("A jelszavad nagyon erős!");
}
else if (points == 4)
{
    Console.WriteLine("A jelszavad erős!");
}
else if (points == 3    )
{
    Console.WriteLine("A jelszavad rendben van, de lehetne erősebb!");
}
else if (points == 2)
{
    Console.WriteLine("A jelszavad gyenge, érdemes lenne javítanod rajta!");
}
else if (points == 1)
{
    Console.WriteLine("A jelszavad nagyon gyenge, mindenképp javítanod kellene rajta!");
}
else if (points == 0)
{
    Console.WriteLine("A jelszavad rendkívül gyenge, azonnal meg kellene változtatnod!");
}
else
{
    Console.WriteLine("Hiba történt a jelszavad erősségének ellenőrzése közben.");
    Console.WriteLine(points);
    Console.WriteLine("Ha ez nem egy szám, akkor hiba van a kódban.");
}
Console.WriteLine("Köszönjük, hogy Balázs jelszóellenőrzőjét használtad!");
Console.ReadLine();

// Methods, calling for Uppercase, Lowercase and Special Character

static bool hasCapital(string userPassword)
{
    bool hasUpperCase = false;
foreach (char c in userPassword)
{
    if (char.IsUpper(c))
    {
        hasUpperCase = true;
    }
}
if (hasUpperCase)
{
    Console.WriteLine("A jelszavad tartalmaz nagybetűt, ami jó!");
}
else
{
    Console.WriteLine("A jelszavad nem tartalmaz nagybetűt, ami gyengíti azt!");
}
return hasUpperCase;
}

static bool hasLowerCase(string userPassword)
{
bool hasLowerCase = false;
foreach (char c in userPassword)
{
    if (char.IsLower(c))
    {
        hasLowerCase = true;
    }
}
if (hasLowerCase)
{
    Console.WriteLine("A jelszavad tartalmaz kisbetűt, ami remek!");
}
else
{
    Console.WriteLine("A jelszavad nem tartalmaz kisbetűt, ami gyengíti azt!");
}
return hasLowerCase;
}

static bool hasSpecialCharacter(string userPassword)
{
bool hasSpecialChararcter = false;
foreach (char c in userPassword)
{
if (char.IsPunctuation(c) || char.IsSymbol(c))
    {
        hasSpecialChararcter = true;
    }
}
if (hasSpecialChararcter)
{
    Console.WriteLine("A jelszavad tartalmaz speciális karaktert, ami csodálatos!");
}
else
{
    Console.WriteLine("A jelszavad nem tartalmaz speciális karaktert, ami gyengíti azt!");
}
return hasSpecialChararcter;
}

static bool hasNumber(string userPassword)
{
if (userPassword.Contains("0") || userPassword.Contains("1") || userPassword.Contains("2") || userPassword.Contains("3") || userPassword.Contains("4") || userPassword.Contains("5") || userPassword.Contains("6") || userPassword.Contains("7") || userPassword.Contains("8") || userPassword.Contains("9"))
{
    Console.WriteLine("A jelszavad tartalmaz számot, ami remek!");
}
else
{
    Console.WriteLine("A jelszavad nem tartalmaz számot, ami gyengíti azt!");
}
return userPassword.Contains("0") || userPassword.Contains("1") || userPassword.Contains("2") || userPassword.Contains("3") || userPassword.Contains("4") || userPassword.Contains("5") || userPassword.Contains("6") || userPassword.Contains("7") || userPassword.Contains("8") || userPassword.Contains("9");
}
}
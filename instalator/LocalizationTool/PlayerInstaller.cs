// Warstwa "dla gracza" nad silnikiem LocalizationTool.
//
// Silnik (Program.cs) umie zalatac pliki gry, ale zaklada, ze wszystko jest na swoim
// miejscu: gra wylaczona, katalog zapisywalny, pliki w stanie oryginalnym. Ta klasa
// pilnuje tych zalozen, zanim silnik dotknie czegokolwiek, i sprzata, gdy cos pojdzie zle:
//
//   1. znajduje paczke (folder "dane") i rozpoznaje, dla ktorej gry jest,
//   2. znajduje gre: paczka w/obok gry, biblioteki Steam, rejestr Steam/GOG, typowe
//      katalogi na wszystkich dyskach, sciezka przeciagnieta na .exe albo wpisana recznie,
//   3. sprawdza, czy gra nie jest uruchomiona, czy katalog jest zapisywalny (w razie
//      potrzeby sam prosi o uprawnienia administratora) i czy starczy miejsca,
//   4. przed latkami przywraca ORYGINALY z kopii .bak - dzieki temu ponowna instalacja,
//      aktualizacja spolszczenia i instalacja po "Sprawdz spojnosc plikow" w Steamie
//      zawsze startuja z tego samego punktu i daja ten sam wynik,
//   5. prowadzi dziennik (spolszczenie-pl.json w katalogu gry): przerwana instalacja
//      (zamkniete okno, brak pradu) zostanie rozpoznana i naprawiona przy nastepnym
//      uruchomieniu, a nieudana - od razu wycofana do oryginalu,
//   6. umie odinstalowac spolszczenie,
//   7. zapisuje caly przebieg do pliku logu, ktory gracz moze dolaczyc do zgloszenia.
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.Win32;

static class InstallerSession
{
    // Silnik konczy kazda komende na FinishInstaller(), ktory czeka na klawisz. Gdy
    // silnik dziala pod PlayerInstaller, pauza ma byc jedna - na samym koncu.
    public static bool SuppressPause;
}

sealed record GameDef(
    string Key,
    string Title,
    string DataDirName,
    string ExeName,
    string SteamAppId,
    string[] FolderNames,
    string[] RegistryNameParts,
    string TranslationSubdir,
    // Pliki, ktore instalacja moze zmienic (wzgledem katalogu gry). Przed latkami dostaja
    // kopie .bak, nawet jesli silnik sam by jej nie zrobil.
    string[] TargetFiles,
    // Wzorce plikow-bundli (Reckoning ma hash w nazwie, inny w kazdej wersji gry).
    string[] TargetPatterns)
{
    public string DataDir(string root) => Path.Combine(root, DataDirName);

    public bool IsValidRoot(string? root)
    {
        if (string.IsNullOrWhiteSpace(root)) return false;
        try
        {
            var data = DataDir(root);
            if (!Directory.Exists(data)) return false;
            // Mono (Coteries, Shadows): kod gry w Managed. IL2CPP (Reckoning): GameAssembly.dll.
            // Nie wymagamy konkretnej nazwy .exe - wersje z roznych sklepow potrafia sie
            // roznic wielkoscia liter albo nazwa, a katalog _Data i tak potwierdza gre.
            return File.Exists(Path.Combine(data, "Managed", "Assembly-CSharp.dll"))
                || File.Exists(Path.Combine(root, "GameAssembly.dll"));
        }
        catch { return false; }
    }

    public IEnumerable<string> ExistingTargets(string root)
    {
        foreach (var rel in TargetFiles)
        {
            var p = Path.Combine(root, rel);
            if (File.Exists(p)) yield return p;
        }
        foreach (var pattern in TargetPatterns)
        {
            var dir = Path.Combine(root, Path.GetDirectoryName(pattern)!);
            if (!Directory.Exists(dir)) continue;
            foreach (var p in Directory.EnumerateFiles(dir, Path.GetFileName(pattern)))
                yield return p;
        }
    }
}

sealed record GameCandidate(string Root, string Source);

static class PlayerInstaller
{
    public const string ManifestName = "spolszczenie-pl.json";
    const string BackupSuffix = ".bak";

    public static readonly GameDef Coteries = new(
        "coteries",
        "Vampire: The Masquerade - Coteries of New York",
        "VtM Coteries of New York_Data",
        "VtM Coteries of New York.exe",
        "1096410",
        new[] { "Vampire The Masquerade - Coteries of New York", "Vampire The Masquerade Coteries of New York", "VtM Coteries of New York", "Coteries of New York" },
        new[] { "Coteries of New York" },
        "coteries",
        new[]
        {
            @"VtM Coteries of New York_Data\Managed\Assembly-CSharp.dll",
            @"VtM Coteries of New York_Data\Managed\Assembly-CSharp-firstpass.dll",
            @"VtM Coteries of New York_Data\sharedassets0.assets",
            @"VtM Coteries of New York_Data\sharedassets1.assets",
            @"VtM Coteries of New York_Data\sharedassets2.assets",
            @"VtM Coteries of New York_Data\sharedassets3.assets",
            @"VtM Coteries of New York_Data\sharedassets6.assets",
            @"VtM Coteries of New York_Data\level6",
        },
        Array.Empty<string>());

    public static readonly GameDef Shadows = new(
        "shadows",
        "Vampire: The Masquerade - Shadows of New York",
        "VtM Shadows of New York_Data",
        "VtM Shadows of New York.exe",
        "1279630",
        new[] { "Vampire The Masquerade - Shadows of New York", "Vampire The Masquerade Shadows of New York", "VtM Shadows of New York", "Shadows of New York" },
        new[] { "Shadows of New York" },
        "shadows",
        new[]
        {
            @"VtM Shadows of New York_Data\Managed\Assembly-CSharp.dll",
            @"VtM Shadows of New York_Data\Managed\Assembly-CSharp-firstpass.dll",
            @"VtM Shadows of New York_Data\sharedassets0.assets",
            @"VtM Shadows of New York_Data\sharedassets1.assets",
            @"VtM Shadows of New York_Data\sharedassets3.assets",
            @"VtM Shadows of New York_Data\sharedassets6.assets",
            @"VtM Shadows of New York_Data\level3",
        },
        Array.Empty<string>());

    public static readonly GameDef Reckoning = new(
        "reckoning",
        "Vampire: The Masquerade - Reckoning of New York",
        "VtM Reckoning of New York_Data",
        "VtM Reckoning of New York.exe",
        "2658720",
        new[] { "Vampire The Masquerade - Reckoning of New York", "Vampire The Masquerade Reckoning of New York", "VtM Reckoning of New York", "Reckoning of New York" },
        new[] { "Reckoning of New York" },
        "reckoning_of_new_york",
        new[] { @"VtM Reckoning of New York_Data\StreamingAssets\aa\catalog.json" },
        new[]
        {
            @"VtM Reckoning of New York_Data\StreamingAssets\aa\StandaloneWindows64\lifetimesystems_assets_all_*.bundle",
            @"VtM Reckoning of New York_Data\StreamingAssets\aa\StandaloneWindows64\ui_assets_all_*.bundle",
            @"VtM Reckoning of New York_Data\StreamingAssets\aa\StandaloneWindows64\mainmenusystems_assets_all_*.bundle",
            @"VtM Reckoning of New York_Data\StreamingAssets\aa\StandaloneWindows64\gameplaysystems_assets_all_*.bundle",
        });

    static readonly GameDef[] AllGames = { Coteries, Shadows, Reckoning };

    // Pliki, ktore instalacja Reckoning dokłada do katalogu gry (BepInEx + plugin).
    static readonly string[] ReckoningPluginFiles = { @"BepInEx\plugins\ReckoningPlPlugin.dll", @"BepInEx\plugins\reckoning_pl.txt" };

    static bool _interactive;
    static StreamWriter? _log;
    static string? _logPath;

    public static bool IsPlayerInvocation(string[] args)
    {
        if (args.Length == 0) return true;
        var first = args[0];
        if (IsFlag(first)) return true;
        // Przeciagniecie folderu gry albo pliku .exe na instalator.
        return Directory.Exists(first) || (File.Exists(first) && first.EndsWith(".exe", StringComparison.OrdinalIgnoreCase));
    }

    static bool IsFlag(string a) => a.StartsWith("--", StringComparison.Ordinal) || a.StartsWith('/') && a.Length < 20 && !a.Contains('\\');

    public const string EngineEnvVar = "SPOLSZCZENIE_PL_SILNIK";

    static string EngineCommand(GameDef game) =>
        game == Coteries ? "setup-coteries-native-pl"
        : game == Shadows ? "setup-shadows-native-pl"
        : "setup-reckoning-native-pl";

    // Silnik dziala w osobnym procesie. Gdy sie wywroci, system zamyka wszystkie jego
    // uchwyty do plikow - inaczej wycofanie zmian trafialoby na pliki zablokowane
    // przez ten sam proces (sprawdzone: AssetsTools nie zwalnia pliku po wyjatku).
    static int RunEngineProcess(GameDef game, string root)
    {
        var psi = new ProcessStartInfo(Environment.ProcessPath!)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            WorkingDirectory = AppContext.BaseDirectory,
        };
        psi.ArgumentList.Add(EngineCommand(game));
        psi.ArgumentList.Add(root);
        psi.Environment[EngineEnvVar] = "1";

        using var p = new Process { StartInfo = psi };
        p.OutputDataReceived += (_, e) => { if (e.Data != null) Console.WriteLine(e.Data); };
        p.ErrorDataReceived += (_, e) => { if (e.Data != null) Console.Error.WriteLine(e.Data); };
        p.Start();
        p.StandardInput.Close();
        p.BeginOutputReadLine();
        p.BeginErrorReadLine();
        p.WaitForExit();
        return p.ExitCode;
    }

    public static int Run(string[] args, Func<GameDef, string, int> runEngine)
    {
        // Silnik w tym samym procesie zostaje tylko jako zapasowa droga dla testow.
        if (Environment.GetEnvironmentVariable("SPOLSZCZENIE_PL_W_PROCESIE") != "1")
            runEngine = RunEngineProcess;

        var exeDir = AppContext.BaseDirectory.TrimEnd('\\', '/');
        // Po "Uruchom jako administrator" albo ze skrotu katalog biezacy bywa inny
        // (np. C:\Windows\System32). Silnik szuka zasobow takze wzgledem katalogu
        // biezacego, wiec ustawiamy go na katalog instalatora - jedno zrodlo prawdy.
        try { Environment.CurrentDirectory = exeDir; } catch { }

        var flags = new HashSet<string>(args.Where(IsFlag).Select(a => a.TrimStart('-', '/').ToLowerInvariant()));
        var pathArg = args.FirstOrDefault(a => !IsFlag(a));
        _interactive = !Console.IsInputRedirected && !flags.Contains("bez-pytan");
        var uninstall = flags.Contains("odinstaluj") || flags.Contains("uninstall");
        var checkOnly = flags.Contains("sprawdz");
        var elevatedChild = flags.Contains("po-podniesieniu");
        InstallerSession.SuppressPause = true;

        try { Console.OutputEncoding = Encoding.UTF8; } catch { }
        StartLog(exeDir);

        int code;
        try
        {
            code = RunCore(exeDir, pathArg, uninstall, checkOnly, elevatedChild, runEngine);
        }
        catch (Exception ex)
        {
            Err("");
            Err("Nieoczekiwany blad instalatora: " + ex.Message);
            Log(ex.ToString());
            code = 99;
        }

        if (_logPath != null)
        {
            Say("");
            Say($"Pelny zapis przebiegu: {_logPath}");
            Say("(dolacz ten plik, jesli zglaszasz problem)");
        }
        _log?.Flush();
        if (_interactive)
        {
            Say("");
            Say("Nacisnij dowolny klawisz, aby zamknac to okno...");
            try { Console.ReadKey(true); } catch { }
        }
        _log?.Dispose();
        return code;
    }

    static int RunCore(string exeDir, string? pathArg, bool uninstall, bool checkOnly, bool elevatedChild, Func<GameDef, string, int> runEngine)
    {
        var game = DetectPackageGame(exeDir);
        var version = ReadPackageVersion(exeDir);
        Banner(game, version, uninstall);

        if (game is null)
            return ExplainMissingPackage(exeDir);

        var root = ResolveGameRoot(game, exeDir, pathArg);
        if (root is null)
            return 2;

        Say($"Katalog gry: {root}");
        if (checkOnly)
        {
            Say("Tryb --sprawdz: gra znaleziona, niczego nie zmieniam.");
            return 0;
        }

        if (!WaitUntilGameClosed(game, root))
            return 3;

        var access = CheckWriteAccess(game, root);
        if (access == AccessResult.NeedsElevation)
            return elevatedChild ? Fail(4, "Nawet z uprawnieniami administratora nie da sie zapisac plikow gry.",
                                             "Sprawdz, czy antywirus nie blokuje katalogu gry, i sprobuj ponownie.")
                                 : RelaunchElevated(root, uninstall);
        if (access == AccessResult.Locked)
            return 3;

        if (!CheckFreeSpace(game, root))
            return 5;

        return uninstall ? Uninstall(game, root) : Install(game, root, version, runEngine);
    }

    // ------------------------------------------------------------------ instalacja

    static int Install(GameDef game, string root, string version, Func<GameDef, string, int> runEngine)
    {
        var manifestPath = Path.Combine(root, ManifestName);
        var previous = ReadManifest(manifestPath);

        Say("");
        Say("Przygotowanie: przywracanie oryginalnych plikow gry z kopii zapasowych...");
        PrepareOriginals(game, root, previous);

        // Kopie oryginalow robimy sami, zanim silnik cokolwiek zmieni. Silnik tez robi
        // .bak, ale nie dla kazdego pliku i nie zawsze przed pierwsza zmiana.
        foreach (var target in game.ExistingTargets(root))
        {
            var bak = target + BackupSuffix;
            if (!File.Exists(bak))
                File.Copy(target, bak);
        }

        var bepInExExisted = Directory.Exists(Path.Combine(root, "BepInEx", "core"));
        var appIdExisted = File.Exists(Path.Combine(root, "steam_appid.txt"));
        var before = SnapshotData(game, root);

        WriteManifest(manifestPath, new JsonObject
        {
            ["format"] = 1,
            ["gra"] = game.Key,
            ["wersja"] = version,
            ["stan"] = "w-trakcie",
            ["data"] = DateTime.Now.ToString("s"),
            ["bepinexOdNas"] = game == Reckoning ? (!bepInExExisted || (previous?["bepinexOdNas"]?.GetValue<bool>() ?? false)) : false,
            ["steamAppIdOdNas"] = game == Reckoning ? (!appIdExisted || (previous?["steamAppIdOdNas"]?.GetValue<bool>() ?? false)) : false,
        });

        Say("");
        Say("Instalacja spolszczenia:");
        Say("------------------------------------------------------------");
        int engineCode;
        try
        {
            engineCode = runEngine(game, root);
        }
        catch (Exception ex)
        {
            Err("Silnik instalatora przerwal prace: " + ex.Message);
            Log(ex.ToString());
            engineCode = 1;
        }
        Say("------------------------------------------------------------");

        string? verifyError = engineCode == 0 ? Verify(game, root) : null;
        if (engineCode != 0 || verifyError != null)
        {
            if (verifyError != null) Err("Kontrola po instalacji: " + verifyError);
            Rollback(game, root, bepInExExisted);
            return Fail(10,
                "INSTALACJA NIE POWIODLA SIE.",
                "Gra zostala przywrocona do stanu oryginalnego - mozesz w nia grac po angielsku.",
                "Przyczyna jest opisana powyzej. Jesli nie wiesz, co z nia zrobic, zglos problem",
                "i dolacz plik logu (sciezka ponizej).");
        }

        // Zmiana bez kopii zapasowej oznacza, ze nie umielibysmy jej cofnac. To blad
        // pakowania, nie gracza - ale lepiej wiedziec, niz odkryc to przy deinstalacji.
        foreach (var rel in ChangedWithoutBackup(before, SnapshotData(game, root)))
            Log($"UWAGA (dla autora): zmieniony plik bez kopii .bak: {rel}");

        var files = new JsonObject();
        foreach (var (target, bak) in EnumerateBackups(game, root))
        {
            var hash = Sha256(target);
            // Plik, ktorego instalacja nie zmienila, nie potrzebuje kopii - nie zasmiecamy
            // katalogu gry i nie zajmujemy miejsca na dysku.
            if (new FileInfo(target).Length == new FileInfo(bak).Length && hash == Sha256(bak))
            {
                File.Delete(bak);
                continue;
            }
            files[Rel(root, target)] = hash;
        }

        var manifest = ReadManifest(manifestPath) ?? new JsonObject();
        manifest["stan"] = "zainstalowane";
        manifest["pliki"] = files;
        manifest["data"] = DateTime.Now.ToString("s");
        WriteManifest(manifestPath, manifest);

        Say("");
        Say("============================================================");
        Say(" GOTOWE - spolszczenie zainstalowane.");
        Say(" Uruchom gre i w ustawieniach wybierz jezyk: Polski.");
        if (game == Reckoning)
        {
            Say(" Pierwsze uruchomienie po instalacji trwa dluzej (do ok. minuty");
            Say(" na czarnym ekranie) - to jednorazowe, kolejne starty sa normalne.");
        }
        Say(" Po aktualizacji gry albo \"Sprawdz spojnosc plikow\" w Steamie");
        Say(" po prostu uruchom ten instalator jeszcze raz.");
        Say("============================================================");
        return 0;
    }

    // Doprowadza kazdy plik, ktory ma kopie .bak, do stanu oryginalnego:
    //   - instalacja przerwana albo plik jest naszym wynikiem  -> przywroc z .bak,
    //   - plik rozni sie od tego, co zapisalismy ostatnio      -> podmienil go Steam
    //     (aktualizacja / weryfikacja): to on jest nowym oryginalem, stara kopia idzie do kosza,
    //   - brak dziennika (instalacja starszym instalatorem)    -> przywroc z .bak.
    static void PrepareOriginals(GameDef game, string root, JsonObject? manifest)
    {
        var interrupted = manifest?["stan"]?.GetValue<string>() == "w-trakcie";
        if (interrupted)
            Say("  Poprzednia instalacja zostala przerwana - naprawiam.");

        var known = manifest?["pliki"] as JsonObject;
        var restored = 0;
        var refreshed = 0;

        // Aktualizacja Reckoning zmienia nazwy bundli (hash w nazwie). Kopie starych
        // plikow, ktorych juz nie ma, sa bezuzyteczne - sprzatamy je.
        if (known != null)
        {
            foreach (var (rel, _) in known)
            {
                var target = Path.Combine(root, rel.Replace('/', '\\'));
                if (!File.Exists(target)) DeleteQuietly(target + BackupSuffix);
            }
        }
        foreach (var (target, bak) in EnumerateBackups(game, root))
        {
            var rel = Rel(root, target);
            DeleteQuietly(target + ".tmp");

            var recorded = known?[rel]?.GetValue<string>();
            if (!interrupted && recorded != null && !string.Equals(Sha256(target), recorded, StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(bak);
                refreshed++;
                Log($"  nowy oryginal (podmieniony przez Steam/aktualizacje): {rel}");
                continue;
            }

            File.Copy(bak, target, true);
            restored++;
            Log($"  przywrocono z kopii: {rel}");
        }

        if (game == Reckoning)
        {
            // Bez slotu PL w bundlu plugin zawiesilby gre na ekranie ladowania. Na czas
            // instalacji plugin znika; silnik wgra go z powrotem po przygotowaniu bundla.
            foreach (var rel in ReckoningPluginFiles)
                DeleteQuietly(Path.Combine(root, rel));
        }

        Say($"  Przywrocone oryginaly: {restored}" + (refreshed > 0 ? $", pliki odswiezone przez Steam: {refreshed}" : "") + ".");
    }

    static void Rollback(GameDef game, string root, bool bepInExExisted)
    {
        Say("");
        Say("Wycofywanie zmian...");
        // Najpierw plugin: plugin bez slotu PL w bundlu zawiesza gre, a bundel za chwile
        // wraca do oryginalu.
        if (game == Reckoning)
            RemoveReckoningRuntime(root, removeBepInEx: !bepInExExisted, removeAppId: false);
        var n = 0;
        foreach (var (target, bak) in EnumerateBackups(game, root))
        {
            for (var attempt = 1; ; attempt++)
            {
                try { File.Copy(bak, target, true); n++; break; }
                catch (IOException) when (attempt < 5) { Thread.Sleep(1000); }
                catch (Exception ex)
                {
                    Err($"  Nie udalo sie przywrocic {Rel(root, target)}: {ex.Message}");
                    Err("  Uruchom instalator ponownie - przy starcie dokonczy przywracanie.");
                    // Dziennik zostaje w stanie "w-trakcie", wiec nastepne uruchomienie
                    // przywroci oryginaly, zanim zrobi cokolwiek innego.
                    return;
                }
            }
            DeleteQuietly(target + ".tmp");
        }
        DeleteQuietly(Path.Combine(root, ManifestName));
        Say($"  Przywrocono {n} plikow.");
    }

    // ------------------------------------------------------------------ deinstalacja

    static int Uninstall(GameDef game, string root)
    {
        var manifestPath = Path.Combine(root, ManifestName);
        var manifest = ReadManifest(manifestPath);
        var known = manifest?["pliki"] as JsonObject;
        var interrupted = manifest?["stan"]?.GetValue<string>() == "w-trakcie";

        var backups = EnumerateBackups(game, root).ToList();
        var pluginPresent = game == Reckoning && ReckoningPluginFiles.Any(r => File.Exists(Path.Combine(root, r)));
        if (backups.Count == 0 && manifest is null && !pluginPresent)
        {
            Say("");
            Say("Nie widze tu spolszczenia (brak kopii zapasowych i dziennika instalacji).");
            Say("Gra jest w stanie oryginalnym - nie ma czego odinstalowywac.");
            return 0;
        }

        Say("");
        Say("Odinstalowywanie spolszczenia...");
        var restored = 0;
        foreach (var (target, bak) in backups)
        {
            var rel = Rel(root, target);
            var recorded = known?[rel]?.GetValue<string>();
            if (!interrupted && recorded != null && !string.Equals(Sha256(target), recorded, StringComparison.OrdinalIgnoreCase))
                Log($"  {rel}: plik juz jest oryginalny (podmieniony przez Steam) - zostawiam");
            else
            {
                File.Copy(bak, target, true);
                restored++;
                Log($"  przywrocono: {rel}");
            }
            File.Delete(bak);
        }

        if (game == Reckoning)
        {
            var byUs = manifest?["bepinexOdNas"]?.GetValue<bool>();
            var appIdByUs = manifest?["steamAppIdOdNas"]?.GetValue<bool>() ?? true;
            RemoveReckoningRuntime(root, removeBepInEx: byUs ?? true, removeAppId: appIdByUs);
        }

        DeleteQuietly(manifestPath);
        Say($"  Przywrocone oryginalne pliki: {restored}.");
        Say("");
        Say("============================================================");
        Say(" GOTOWE - spolszczenie odinstalowane, gra jest w wersji oryginalnej.");
        Say(" Folder z instalatorem mozesz teraz usunac.");
        Say("============================================================");
        return 0;
    }

    static void RemoveReckoningRuntime(string root, bool removeBepInEx, bool removeAppId)
    {
        foreach (var rel in ReckoningPluginFiles)
            DeleteQuietly(Path.Combine(root, rel));

        var pluginsDir = Path.Combine(root, "BepInEx", "plugins");
        var otherPlugins = Directory.Exists(pluginsDir) && Directory.EnumerateFiles(pluginsDir, "*.dll", SearchOption.AllDirectories).Any();
        if (removeBepInEx && !otherPlugins)
        {
            // Usuwamy dokladnie to, co przywiozla paczka BepInEx (+ to, co sam wygenerowal
            // w swoim katalogu) - nic wiecej z katalogu gry.
            foreach (var name in BepInExTopLevelEntries())
            {
                var p = Path.Combine(root, name);
                if (Directory.Exists(p)) { try { Directory.Delete(p, true); } catch (Exception ex) { Err($"  Nie udalo sie usunac {name}: {ex.Message}"); } }
                else DeleteQuietly(p);
            }
            Say("  Usunieto BepInEx.");
        }
        else if (otherPlugins)
        {
            Say("  BepInEx zostaje - sa w nim inne mody.");
        }

        if (removeAppId)
        {
            var appId = Path.Combine(root, "steam_appid.txt");
            if (File.Exists(appId) && File.ReadAllText(appId).Trim() == Reckoning.SteamAppId)
                DeleteQuietly(appId);
        }
    }

    static IEnumerable<string> BepInExTopLevelEntries()
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "BepInEx", "winhttp.dll", "doorstop_config.ini", ".doorstop_version", "dotnet", "changelog.txt" };
        var zip = FindResource("plugin", "BepInEx_IL2CPP.zip");
        if (zip != null)
        {
            try
            {
                using var z = ZipFile.OpenRead(zip);
                names = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "BepInEx" };
                foreach (var e in z.Entries)
                {
                    var first = e.FullName.Replace('\\', '/').Split('/')[0];
                    if (first.Length > 0) names.Add(first);
                }
            }
            catch { }
        }
        // changelog.txt nalezy do samej gry (Reckoning ma swoj) - nigdy go nie ruszamy.
        names.Remove("changelog.txt");
        return names;
    }

    // ------------------------------------------------------------------ kontrola

    static string? Verify(GameDef game, string root)
    {
        if (game == Reckoning)
        {
            var dll = Path.Combine(root, ReckoningPluginFiles[0]);
            var dict = Path.Combine(root, ReckoningPluginFiles[1]);
            if (!File.Exists(dll)) return "brak pluginu BepInEx\\plugins\\ReckoningPlPlugin.dll";
            if (!File.Exists(dict) || new FileInfo(dict).Length < 100_000) return "slownik reckoning_pl.txt nie powstal albo jest pusty";
            if (!File.Exists(Path.Combine(root, "winhttp.dll"))) return "brak winhttp.dll (BepInEx nie zostal rozpakowany)";
            return null;
        }

        // Coteries/Shadows: opcja "Polski" jest wstrzykiwana do kodu gry jako napis.
        var asm = Path.Combine(game.DataDir(root), "Managed", "Assembly-CSharp.dll");
        if (!File.Exists(asm)) return "brak Assembly-CSharp.dll";
        var needle = Encoding.Unicode.GetBytes("Polski");
        var bytes = File.ReadAllBytes(asm);
        if (bytes.AsSpan().IndexOf(needle) < 0) return "w kodzie gry nie ma opcji jezyka \"Polski\"";
        return null;
    }

    // ------------------------------------------------------------------ wykrywanie paczki

    static GameDef? DetectPackageGame(string exeDir)
    {
        foreach (var g in AllGames)
            if (FindResource("translation_work", g.TranslationSubdir) != null)
                return g;
        return null;
    }

    static string? FindResource(params string[] segments)
    {
        var baseDir = AppContext.BaseDirectory;
        foreach (var root in new[] { baseDir, Path.Combine(baseDir, "dane"), Path.Combine(baseDir, "installer") })
        {
            var p = Path.Combine(new[] { root }.Concat(segments).ToArray());
            if (Directory.Exists(p) || File.Exists(p)) return p;
        }
        return null;
    }

    static string ReadPackageVersion(string exeDir)
    {
        var f = FindResource("wersja.txt");
        try { if (f != null && File.Exists(f)) return File.ReadAllText(f).Trim(); } catch { }
        return "wersja robocza";
    }

    static int ExplainMissingPackage(string exeDir)
    {
        var temp = Path.GetTempPath().TrimEnd('\\');
        var fromZip = exeDir.StartsWith(temp, StringComparison.OrdinalIgnoreCase) || exeDir.Contains(".zip", StringComparison.OrdinalIgnoreCase);
        if (fromZip)
            return Fail(1,
                "Instalator zostal uruchomiony prosto z archiwum ZIP.",
                "Najpierw rozpakuj CALE archiwum: kliknij je prawym przyciskiem ->",
                "\"Wyodrebnij wszystkie...\", a potem uruchom instalator z rozpakowanego folderu.");
        return Fail(1,
            "Obok instalatora brakuje folderu \"dane\" ze spolszczeniem.",
            "Rozpakuj CALE archiwum (nie tylko plik .exe) i uruchom instalator",
            "z rozpakowanego folderu - plik .exe i folder \"dane\" musza lezec obok siebie.");
    }

    // ------------------------------------------------------------------ wykrywanie gry

    static string? ResolveGameRoot(GameDef game, string exeDir, string? pathArg)
    {
        if (pathArg != null)
        {
            var fromArg = NormalizeUserPath(game, pathArg);
            if (fromArg != null) return fromArg;
            Fail(2, $"Podana sciezka nie wyglada na katalog gry {game.Title}:", "  " + pathArg,
                $"Wskaz folder, w ktorym jest \"{game.ExeName}\" i folder \"{game.DataDirName}\".");
            return null;
        }

        var candidates = FindGameCandidates(game, exeDir).ToList();
        var near = candidates.FirstOrDefault(c => c.Source == "obok instalatora");
        if (near != null) return near.Root;

        if (candidates.Count == 1)
        {
            Say($"Znaleziono gre ({candidates[0].Source}).");
            return candidates[0].Root;
        }

        if (candidates.Count > 1)
        {
            if (!_interactive)
            {
                Say($"Znaleziono {candidates.Count} instalacje gry - wybieram pierwsza ({candidates[0].Source}).");
                return candidates[0].Root;
            }
            Say("");
            Say("Znalazlem gre w kilku miejscach:");
            for (var i = 0; i < candidates.Count; i++)
                Say($"  [{i + 1}] {candidates[i].Root}   ({candidates[i].Source})");
            while (true)
            {
                Console.Write($"Ktora spolszczyc? Wpisz numer (1-{candidates.Count}) i nacisnij Enter: ");
                var line = Console.ReadLine();
                Log("> " + line);
                if (line is null) return null;
                if (int.TryParse(line.Trim(), out var k) && k >= 1 && k <= candidates.Count)
                    return candidates[k - 1].Root;
            }
        }

        Say("");
        Say($"Nie znalazlem gry {game.Title}.");
        if (!_interactive)
        {
            Fail(2, "Podaj sciezke do katalogu gry jako argument instalatora.");
            return null;
        }

        Say("Wskaz ja recznie: PRZECIAGNIJ do tego okna plik gry");
        Say($"  \"{game.ExeName}\"  (albo caly folder gry) i nacisnij Enter.");
        Say("Mozesz tez wkleic sciezke. W Steamie: prawy przycisk na grze ->");
        Say("Zarzadzaj -> Przegladaj pliki lokalne, potem skopiuj adres z paska.");
        for (var attempt = 0; attempt < 5; attempt++)
        {
            Console.Write("> ");
            var line = Console.ReadLine();
            Log("> " + line);
            if (string.IsNullOrWhiteSpace(line)) { if (line is null) break; continue; }
            var root = NormalizeUserPath(game, line);
            if (root != null) return root;
            Say($"To nie jest katalog gry {game.Title}. Sprobuj jeszcze raz (pusty Enter = pomin).");
        }
        Fail(2, "Nie wskazano katalogu gry.");
        return null;
    }

    static string? NormalizeUserPath(GameDef game, string raw)
    {
        var s = raw.Trim().Trim('"', '\'', ' ');
        if (s.Length == 0) return null;
        try
        {
            s = Path.GetFullPath(Environment.ExpandEnvironmentVariables(s));
            if (File.Exists(s)) s = Path.GetDirectoryName(s)!;
            for (var dir = s; !string.IsNullOrEmpty(dir); dir = Path.GetDirectoryName(dir))
            {
                // Ktos moze wskazac folder _Data, Managed albo cos jeszcze glebiej.
                if (game.IsValidRoot(dir)) return dir;
                foreach (var name in game.FolderNames)
                    if (game.IsValidRoot(Path.Combine(dir, name))) return Path.Combine(dir, name);
                if (Path.GetPathRoot(dir) == dir) break;
            }
        }
        catch { }
        return null;
    }

    public static IEnumerable<GameCandidate> FindGameCandidates(GameDef game, string exeDir)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var results = new List<GameCandidate>();

        void Add(string? path, string source)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            string full;
            try { full = Path.GetFullPath(path.Trim().Trim('"')).TrimEnd('\\'); } catch { return; }
            if (!seen.Add(full)) return;
            if (game.IsValidRoot(full)) results.Add(new GameCandidate(full, source));
        }

        // 1. Paczka w katalogu gry (dowolnie gleboko) albo obok niego.
        var starts = new[] { exeDir, Environment.CurrentDirectory }.Distinct(StringComparer.OrdinalIgnoreCase);
        foreach (var start in starts)
        {
            var ancestors = new List<string>();
            for (var d = start; !string.IsNullOrEmpty(d); d = Path.GetDirectoryName(d)) ancestors.Add(d);
            foreach (var d in ancestors)
            {
                Add(d, "obok instalatora");
                foreach (var n in game.FolderNames) Add(Path.Combine(d, n), "obok instalatora");
            }
            foreach (var d in ancestors.Take(2))
            {
                try { foreach (var sub in Directory.EnumerateDirectories(d).Take(300)) Add(sub, "obok instalatora"); }
                catch { }
            }
        }

        // 2. Biblioteki Steam.
        foreach (var lib in SteamLibraries())
        {
            var common = Path.Combine(lib, "steamapps", "common");
            var acf = Path.Combine(lib, "steamapps", $"appmanifest_{game.SteamAppId}.acf");
            try
            {
                if (File.Exists(acf))
                {
                    var m = Regex.Match(File.ReadAllText(acf), "\"installdir\"\\s+\"([^\"]+)\"", RegexOptions.IgnoreCase);
                    if (m.Success) Add(Path.Combine(common, m.Groups[1].Value), "Steam");
                }
            }
            catch { }
            foreach (var n in game.FolderNames) Add(Path.Combine(common, n), "Steam");
        }

        // 3. Rejestr: odinstalowanie (Steam, GOG, inne) i GOG Galaxy.
        foreach (var (path, source) in RegistryLocations(game)) Add(path, source);

        // 4. Typowe katalogi na wszystkich dyskach.
        foreach (var drive in SafeDrives())
        {
            foreach (var parent in new[]
            {
                @"SteamLibrary\steamapps\common", @"Steam\steamapps\common",
                @"Program Files (x86)\Steam\steamapps\common", @"Program Files\Steam\steamapps\common",
                @"GOG Games", @"Program Files (x86)\GOG Galaxy\Games", @"Program Files\GOG Galaxy\Games",
                @"Games", @"Gry", @"Epic Games",
            })
            {
                foreach (var n in game.FolderNames) Add(Path.Combine(drive, parent, n), "znaleziona na dysku");
            }
        }

        return results;
    }

    static IEnumerable<string> SafeDrives()
    {
        DriveInfo[] drives;
        try { drives = DriveInfo.GetDrives(); } catch { yield break; }
        foreach (var d in drives)
        {
            bool ok;
            try { ok = d.DriveType == DriveType.Fixed && d.IsReady; } catch { ok = false; }
            if (ok) yield return d.RootDirectory.FullName;
        }
    }

    static IEnumerable<string> SteamLibraries()
    {
        var steamRoots = new List<string>();
        if (OperatingSystem.IsWindows())
        {
            try { if (Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) is string a) steamRoots.Add(a.Replace('/', '\\')); } catch { }
            try { if (Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath", null) is string b) steamRoots.Add(b); } catch { }
            try { if (Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam", "InstallPath", null) is string c) steamRoots.Add(c); } catch { }
        }

        var libs = new List<string>();
        foreach (var s in steamRoots.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            libs.Add(s);
            foreach (var vdf in new[] { Path.Combine(s, "steamapps", "libraryfolders.vdf"), Path.Combine(s, "config", "libraryfolders.vdf") })
            {
                try
                {
                    if (!File.Exists(vdf)) continue;
                    foreach (Match m in Regex.Matches(File.ReadAllText(vdf), "\"(?:path|\\d+)\"\\s+\"([^\"]+)\""))
                    {
                        var p = m.Groups[1].Value.Replace(@"\\", @"\");
                        if (p.Contains(':')) libs.Add(p);
                    }
                }
                catch { }
            }
        }
        return libs.Distinct(StringComparer.OrdinalIgnoreCase);
    }

    static IEnumerable<(string path, string source)> RegistryLocations(GameDef game)
    {
        var results = new List<(string, string)>();
        if (!OperatingSystem.IsWindows()) return results;

        foreach (var hive in new[] { RegistryHive.LocalMachine, RegistryHive.CurrentUser })
        foreach (var view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
        {
            try
            {
                using var baseKey = RegistryKey.OpenBaseKey(hive, view);
                using var uninstall = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall");
                if (uninstall != null)
                {
                    foreach (var name in uninstall.GetSubKeyNames())
                    {
                        using var k = uninstall.OpenSubKey(name);
                        if (k == null) continue;
                        var display = k.GetValue("DisplayName") as string ?? "";
                        var isSteam = name.Equals("Steam App " + game.SteamAppId, StringComparison.OrdinalIgnoreCase);
                        if (!isSteam && !game.RegistryNameParts.Any(p => display.Contains(p, StringComparison.OrdinalIgnoreCase))) continue;
                        if (k.GetValue("InstallLocation") is string loc && loc.Length > 0)
                            results.Add((loc, isSteam ? "Steam" : name.Contains("_is1") || display.Length > 0 ? "rejestr Windows" : "rejestr"));
                    }
                }

                using var gog = baseKey.OpenSubKey(@"SOFTWARE\GOG.com\Games");
                if (gog != null)
                {
                    foreach (var name in gog.GetSubKeyNames())
                    {
                        using var k = gog.OpenSubKey(name);
                        var gname = k?.GetValue("gameName") as string ?? k?.GetValue("GAMENAME") as string ?? "";
                        if (!game.RegistryNameParts.Any(p => gname.Contains(p, StringComparison.OrdinalIgnoreCase))) continue;
                        if ((k?.GetValue("path") ?? k?.GetValue("PATH")) is string loc && loc.Length > 0)
                            results.Add((loc, "GOG"));
                    }
                }
            }
            catch { }
        }
        return results;
    }

    // ------------------------------------------------------------------ warunki wstepne

    static bool WaitUntilGameClosed(GameDef game, string root)
    {
        for (var attempt = 0; ; attempt++)
        {
            var running = RunningGameProcesses(game, root);
            if (running.Count == 0) return true;

            Say("");
            Say("Gra jest teraz uruchomiona - instalator nie moze zmieniac jej plikow.");
            if (!_interactive || attempt >= 10)
            {
                Fail(3, "Zamknij gre i uruchom instalator ponownie.");
                return false;
            }
            Say("Zamknij gre (calkowicie, takze z zasobnika) i nacisnij Enter.");
            Console.ReadLine();
        }
    }

    static List<string> RunningGameProcesses(GameDef game, string root)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { Path.GetFileNameWithoutExtension(game.ExeName) };
        try
        {
            foreach (var exe in Directory.EnumerateFiles(root, "*.exe"))
            {
                var n = Path.GetFileNameWithoutExtension(exe);
                if (!n.StartsWith("Unity", StringComparison.OrdinalIgnoreCase)) names.Add(n);
            }
        }
        catch { }

        // Instalator moze lezec prosto w katalogu gry - nie wolno wziac go za gre.
        names.Remove(Path.GetFileNameWithoutExtension(Environment.ProcessPath ?? ""));

        var found = new List<string>();
        foreach (var n in names)
        {
            try
            {
                foreach (var p in Process.GetProcessesByName(n))
                {
                    using (p)
                    {
                        if (p.Id == Environment.ProcessId) continue;
                        string? path = null;
                        try { path = p.MainModule?.FileName; } catch { }
                        // Bez dostepu do sciezki (inny uzytkownik/proces chroniony) zakladamy
                        // ostroznie, ze to nasza gra.
                        if (path == null || path.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                            found.Add(n);
                    }
                }
            }
            catch { }
        }
        return found;
    }

    enum AccessResult { Ok, NeedsElevation, Locked }

    static AccessResult CheckWriteAccess(GameDef game, string root)
    {
        var dirs = new List<string> { root, game.DataDir(root) };
        dirs.AddRange(game.ExistingTargets(root).Select(Path.GetDirectoryName).Where(d => d != null)!);
        foreach (var dir in dirs.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var probe = Path.Combine(dir, $".spolszczenie-test-{Environment.ProcessId}.tmp");
            try
            {
                File.WriteAllText(probe, "ok");
                File.Delete(probe);
            }
            catch (UnauthorizedAccessException) { return AccessResult.NeedsElevation; }
            catch (IOException ex)
            {
                Err($"Nie moge zapisac w {dir}: {ex.Message}");
                Fail(4, "Sprawdz, czy dysk nie jest pelny ani tylko do odczytu.");
                return AccessResult.Locked;
            }
        }

        foreach (var target in game.ExistingTargets(root).Concat(EnumerateBackups(game, root).Select(b => b.bak)))
        {
            try
            {
                if (new FileInfo(target).IsReadOnly) File.SetAttributes(target, File.GetAttributes(target) & ~FileAttributes.ReadOnly);
                using var _ = new FileStream(target, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (UnauthorizedAccessException) { return AccessResult.NeedsElevation; }
            catch (IOException)
            {
                Err("");
                Err($"Plik gry jest zablokowany przez inny program: {Rel(root, target)}");
                Fail(3, "Zamknij gre, edytory/narzedzia do modow i Steam (jesli wlasnie",
                        "aktualizuje gre), a potem uruchom instalator ponownie.");
                return AccessResult.Locked;
            }
        }
        return AccessResult.Ok;
    }

    static int RelaunchElevated(string root, bool uninstall)
    {
        Say("");
        Say("Katalog gry jest chroniony przez Windows - potrzebne sa uprawnienia administratora.");
        if (IsAdministrator())
            return Fail(4, "Brak dostepu do plikow gry mimo uprawnien administratora.",
                "Sprawdz, czy antywirus (np. \"Kontrolowany dostep do folderow\") nie blokuje katalogu gry.");
        Say("Za chwile Windows zapyta o zgode - kliknij \"Tak\".");
        try
        {
            var psi = new ProcessStartInfo(Environment.ProcessPath!)
            {
                UseShellExecute = true,
                Verb = "runas",
                WorkingDirectory = AppContext.BaseDirectory,
            };
            psi.ArgumentList.Add(root);
            psi.ArgumentList.Add("--po-podniesieniu");
            if (uninstall) psi.ArgumentList.Add("--odinstaluj");
            using var p = Process.Start(psi);
            if (p == null) return Fail(4, "Nie udalo sie uruchomic instalatora jako administrator.");
            Say("Instalacja trwa w nowym oknie...");
            p.WaitForExit();
            Say(p.ExitCode == 0 ? "Zakonczono pomyslnie (szczegoly w drugim oknie)." : $"Drugie okno zakonczylo sie bledem ({p.ExitCode}).");
            return p.ExitCode;
        }
        catch (Win32Exception)
        {
            return Fail(4, "Nie udzielono zgody administratora - nic nie zostalo zmienione.",
                "Uruchom instalator ponownie i kliknij \"Tak\" w okienku Windows,",
                "albo kliknij go prawym przyciskiem -> \"Uruchom jako administrator\".");
        }
    }

    static bool IsAdministrator()
    {
        if (!OperatingSystem.IsWindows()) return false;
        try { return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator); }
        catch { return false; }
    }

    static bool CheckFreeSpace(GameDef game, string root)
    {
        try
        {
            // Najgorszy przypadek: kopia .bak kazdego pliku + plik tymczasowy przy zapisie.
            long need = 0;
            foreach (var t in game.ExistingTargets(root))
            {
                var len = new FileInfo(t).Length;
                need += File.Exists(t + BackupSuffix) ? len : 2 * len;
            }
            need += 300L * 1024 * 1024;
            var free = new DriveInfo(Path.GetPathRoot(root)!).AvailableFreeSpace;
            if (free >= need) return true;
            Fail(5, $"Za malo miejsca na dysku {Path.GetPathRoot(root)}: wolne {free / 1048576} MB, potrzeba okolo {need / 1048576} MB.",
                "Zwolnij miejsce i uruchom instalator ponownie.");
            return false;
        }
        catch { return true; }
    }

    // ------------------------------------------------------------------ pliki i dziennik

    static IEnumerable<(string target, string bak)> EnumerateBackups(GameDef game, string root)
    {
        var data = game.DataDir(root);
        if (!Directory.Exists(data)) yield break;
        foreach (var bak in Directory.EnumerateFiles(data, "*" + BackupSuffix, SearchOption.AllDirectories))
        {
            var target = bak[..^BackupSuffix.Length];
            if (File.Exists(target)) yield return (target, bak);
        }
    }

    static Dictionary<string, (long, DateTime)> SnapshotData(GameDef game, string root)
    {
        var d = new Dictionary<string, (long, DateTime)>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var f in Directory.EnumerateFiles(game.DataDir(root), "*", SearchOption.AllDirectories))
            {
                if (f.EndsWith(BackupSuffix, StringComparison.OrdinalIgnoreCase)) continue;
                var fi = new FileInfo(f);
                d[f] = (fi.Length, fi.LastWriteTimeUtc);
            }
        }
        catch { }
        return d;
    }

    static IEnumerable<string> ChangedWithoutBackup(Dictionary<string, (long, DateTime)> before, Dictionary<string, (long, DateTime)> after)
    {
        foreach (var (path, state) in after)
        {
            if (before.TryGetValue(path, out var old) && old == state) continue;
            if (!before.ContainsKey(path)) continue; // nowe pliki (np. .tmp) nie sa zmiana oryginalu
            if (!File.Exists(path + BackupSuffix)) yield return path;
        }
    }

    static JsonObject? ReadManifest(string path)
    {
        try { return File.Exists(path) ? JsonNode.Parse(File.ReadAllText(path)) as JsonObject : null; }
        catch { return null; }
    }

    static void WriteManifest(string path, JsonObject manifest)
    {
        var tmp = path + ".tmp";
        File.WriteAllText(tmp, manifest.ToJsonString(new JsonSerializerOptions { WriteIndented = true }), new UTF8Encoding(false));
        File.Move(tmp, path, true);
    }

    static string Sha256(string path)
    {
        using var s = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(s));
    }

    static string Rel(string root, string path) => Path.GetRelativePath(root, path).Replace('\\', '/');

    static void DeleteQuietly(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { }
    }

    // ------------------------------------------------------------------ konsola i log

    static void Banner(GameDef? game, string version, bool uninstall)
    {
        Say("============================================================");
        Say(uninstall ? " DEINSTALACJA SPOLSZCZENIA" : " INSTALATOR SPOLSZCZENIA");
        if (game != null) Say(" " + game.Title);
        Say(" " + version);
        Say("============================================================");
    }

    static void StartLog(string exeDir)
    {
        foreach (var dir in new[] { exeDir, Path.GetTempPath() })
        {
            try
            {
                var path = Path.Combine(dir, "instalator-log.txt");
                _log = new StreamWriter(path, false, new UTF8Encoding(false)) { AutoFlush = true };
                _logPath = path;
                _log.WriteLine($"# {DateTime.Now:s}  {Environment.OSVersion}  admin={IsAdministrator()}");
                _log.WriteLine($"# exe: {Environment.ProcessPath}");
                Console.SetOut(new TeeWriter(Console.Out, _log));
                Console.SetError(new TeeWriter(Console.Error, _log));
                return;
            }
            catch { _log = null; _logPath = null; }
        }
    }

    static void Say(string s) => Console.WriteLine(s);
    static void Err(string s) => Console.Error.WriteLine(s);
    static void Log(string s) { try { _log?.WriteLine(s); } catch { } }

    static int Fail(int code, params string[] lines)
    {
        Err("");
        foreach (var l in lines) Err(l);
        return code;
    }

    sealed class TeeWriter : TextWriter
    {
        readonly TextWriter _a, _b;
        public TeeWriter(TextWriter a, TextWriter b) { _a = a; _b = b; }
        public override Encoding Encoding => _a.Encoding;
        public override void Write(char value) { _a.Write(value); try { _b.Write(value); } catch { } }
        public override void Write(string? value) { _a.Write(value); try { _b.Write(value); } catch { } }
        public override void WriteLine(string? value) { _a.WriteLine(value); try { _b.WriteLine(value); } catch { } }
        public override void Flush() { _a.Flush(); try { _b.Flush(); } catch { } }
    }
}

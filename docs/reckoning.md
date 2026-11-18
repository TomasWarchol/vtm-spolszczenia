# Reckoning of New York — spolszczenie

## Zakres

Dialogi obu postaci (Kali i Pádraic), interfejs, dziennik, kontakty, kompendium, zadania,
osiągnięcia i głosy wewnętrzne — **10 343 z 10 368 pozycji (99,8%)**. Pozostałe 25 to
niedokończone wpisy twórców gry, w których angielski tekst równa się nazwie technicznej.

Protagonistka (Kali) i protagonista (Pádraic) mają osobno dobrane formy gramatyczne.

## Jak to działa

Silnik lokalizacji tej gry (I2 Localization, IL2CPP) rejestruje w pamięci tylko angielski
i francuski — polski dopisany do plików nigdy nie stałby się wybieralny. Dlatego instalacja
ma dwie części, obie konieczne:

1. **Slot językowy w plikach gry** — `Polski/pl` dopisany jako trzeci język do bazy I2
   (bundel `lifetimesystems_assets_all_*.bundle` + `catalog.json`).
2. **Plugin BepInEx** (`BepInEx/plugins/ReckoningPlPlugin.dll`) — dodaje „Polski” do przełącznika
   języków i podaje teksty ze słownika `reckoning_pl.txt`, generowanego ze slotu z punktu 1.

`GameAssembly.dll` **nie jest modyfikowany**. Przełączanie PL → EN → FR działa na żywo.

Instalator zapisuje też `steam_appid.txt` — bez niego gra z BepInEx uruchamia się dwa razy.

## Polskie znaki w czcionkach

Atlasy czcionek w grze kończą się na alfabecie zachodnioeuropejskim (brak `ą ę ć ł ń ś ź ż`).
Instalator przełącza 22 czcionki w trzech bundlach na atlas dynamiczny, a dla kroju dialogów
dokłada oryginalny plik Vollkorn (SIL OFL). Gdyby ten krok się nie powiódł, tekst i tak będzie
po polsku — tylko polskie litery mogą mieć inny krój.

## Co zmienia instalator

- `VtM Reckoning of New York_Data/StreamingAssets/aa/catalog.json` i 4 bundle w `StandaloneWindows64`
  (kopie `.bak`),
- dodaje BepInEx (`BepInEx/`, `dotnet/`, `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version`)
  i `steam_appid.txt`.

Deinstalacja przywraca pliki gry i usuwa BepInEx — chyba że są w nim inne mody, wtedy BepInEx zostaje.

# Dla tłumaczy i programistów

## Struktura

| Katalog | Zawartość |
|---|---|
| `tlumaczenia/` | polskie teksty dla instalatora (tylko polski — bez oryginalnych tekstów gry) |
| `instalator/LocalizationTool/` | instalator: `PlayerInstaller.cs` (warstwa dla gracza) + `Program.cs` (silnik łatający pliki Unity) |
| `instalator/ReckoningPlPlugin/` | źródło pluginu BepInEx dla Reckoning |
| `instalator/lib/` | AssetsTools.NET, Mono.Cecil, `classdata.tpk` |
| `zasoby/` | BepInEx, czcionka, gotowy plugin, pliki dołączane do paczek |
| `build/zbuduj_paczki.py` | budowanie paczek ZIP |
| `testy/` | scenariusze testowe instalatora |

## Budowanie paczek

Wymagane: .NET SDK 8+, Python 3.10+.

```bash
python build/zbuduj_paczki.py --wersja 1.0.0
```

Gotowe archiwa i `SHA256SUMS.txt` lądują w `dist/`.

## Testy instalatora

`testy/scenarios.py` uruchamia instalator na **kopiach** gry (nigdy na oryginale) i sprawdza, że:

| | Scenariusz | Oczekiwany wynik |
|---|---|---|
| S1 | czysta instalacja | sukces; pliki identyczne jak po poprzedniej wersji instalatora |
| S2 | instalacja dwa razy | identyczne pliki |
| S3 | aktualizacja ze starszego instalatora | identyczne pliki |
| S4 | po „Sprawdź spójność plików” w Steamie | identyczne pliki |
| S5 | po aktualizacji gry (nieaktualne kopie `.bak`) | stare kopie zignorowane, identyczne pliki |
| S6 | przerwana instalacja (pół pliku, dziennik „w trakcie”) | naprawa, identyczne pliki |
| S7 | deinstalacja | gra bit w bit jak oryginał |
| S8 | gra uruchomiona | odmowa, zero zmian |
| S9 | plik zablokowany przez inny program | odmowa, zero zmian |
| S10 | paczka poza grą + przeciągnięty plik gry | identyczne pliki |
| S11 | sam `.exe` bez folderu `dane` | czytelna odmowa, zero zmian |
| S12 | plik gry tylko do odczytu | sukces |
| S13 | instalator luzem w katalogu gry | sukces (nie myli siebie z grą) |

## Dziennik instalacji

W katalogu gry powstaje `spolszczenie-pl.json`: stan (`w-trakcie` / `zainstalowane`) i SHA-256
każdego zmienionego pliku. Dzięki temu instalator odróżnia „to nasz plik” od „Steam podmienił plik
na nowy oryginał” i zawsze zaczyna od oryginałów.

## Terminologia

Jedno źródło prawdy dla całej trylogii: [glosariusz.md](glosariusz.md).

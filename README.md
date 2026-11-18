# Spolszczenia trylogii *Vampire: The Masquerade* — New York

Nieoficjalne, fanowskie tłumaczenia na język polski trzech gier studia Draw Distance:

| Gra | Co jest przetłumaczone | Pobierz |
|---|---|---|
| **Coteries of New York** | dialogi (13 444 pozycje), interfejs, leksykon, zadania | [Spolszczenie-Coteries-of-New-York.zip](../../releases/latest) |
| **Shadows of New York** | dialogi (5 706 pozycji), interfejs, leksykon, zadania | [Spolszczenie-Shadows-of-New-York.zip](../../releases/latest) |
| **Reckoning of New York** | dialogi obu postaci, interfejs, dziennik, kontakty, kompendium, osiągnięcia — 99,8% tekstów | [Spolszczenie-Reckoning-of-New-York.zip](../../releases/latest) |

Polski pojawia się w grze jako **dodatkowy język** — angielski i pozostałe zostają nietknięte, można się między nimi przełączać w ustawieniach.

Przetestowane na wersjach ze **Steam**. Instalator rozpoznaje też instalacje z **GOG** (wersja GOG nie była jeszcze testowana — daj znać, jak działa). Wymaga Windows 10 lub 11 (64-bit). Niczego nie trzeba doinstalowywać.

---

## Instalacja (3 kroki)

1. **Pobierz** archiwum ZIP dla swojej gry ze strony [Releases](../../releases/latest)
   (sekcja *Assets* na dole wydania).
2. **Rozpakuj** je: prawy przycisk na pliku → **Wyodrębnij wszystkie…** → **Wyodrębnij**.
   Rozpakowany folder możesz zostawić gdziekolwiek — np. w *Pobranych*.
   *(Najpewniej działa, gdy wrzucisz go do katalogu gry, ale nie jest to konieczne.)*
3. **Uruchom** w rozpakowanym folderze plik **`Zainstaluj spolszczenie.exe`** i poczekaj na napis **GOTOWE**.

Potem włącz grę i w **ustawieniach wybierz język „Polski”**.

> **Windows pokazuje „System Windows ochronił ten komputer”?**
> To standardowe ostrzeżenie dla programów bez płatnego podpisu cyfrowego.
> Kliknij **Więcej informacji** → **Uruchom mimo to**.
> Jeśli wolisz to sprawdzić — sumy SHA-256 każdej paczki są w opisie wydania, a cały kod instalatora jest w tym repozytorium.

### Co instalator robi sam

Instalator jest zrobiony tak, żeby nie dało się go „źle użyć”:

- **sam znajduje grę** — gdy paczka leży w katalogu gry (dowolnie głęboko) albo obok niego, w bibliotekach Steam (na wszystkich dyskach), w rejestrze Steam/GOG i w typowych folderach. Jeśli gra jest w kilku miejscach, zapyta, którą spolszczyć. Gdy nie znajdzie jej wcale, poprosi o **przeciągnięcie pliku gry do okna**;
- **pilnuje warunków** — zatrzyma się, jeśli gra jest włączona; sam poprosi o uprawnienia administratora, gdy gra leży w chronionym folderze; sprawdzi wolne miejsce;
- **robi kopie zapasowe** oryginalnych plików przed jakąkolwiek zmianą;
- **jest bezpieczny przy ponownym uruchomieniu** — instalacja drugi raz, instalacja nowszej wersji spolszczenia, instalacja po aktualizacji gry albo po „Sprawdź spójność plików” w Steamie zawsze dają ten sam, poprawny wynik;
- **wycofuje się przy błędzie** — gdy coś pójdzie nie tak, przywraca grę do oryginału, zamiast zostawić ją w połowie zmian. Przerwana instalacja (zamknięte okno, brak prądu) zostanie naprawiona przy następnym uruchomieniu;
- **zapisuje przebieg** do pliku `instalator-log.txt` obok siebie.

## Aktualizacja spolszczenia

Pobierz nową wersję, rozpakuj i uruchom `Zainstaluj spolszczenie.exe`. Starej nie trzeba odinstalowywać.

## Po aktualizacji gry albo „Sprawdź spójność plików” w Steamie

Steam przywraca wtedy oryginalne pliki, więc gra wraca do angielskiego. **Uruchom instalator jeszcze raz** — to wszystko.

## Odinstalowanie

Uruchom **`Odinstaluj spolszczenie.bat`** z folderu spolszczenia. Gra wróci do wersji oryginalnej (bit w bit), a z katalogu gry znikną wszystkie dodane pliki.

Alternatywa: Steam → prawy przycisk na grze → *Właściwości* → *Zainstalowane pliki* → *Sprawdź spójność plików gry*.

---

## Gdy coś nie działa

| Objaw | Co zrobić |
|---|---|
| Instalator pisze, że brakuje folderu „dane” | Rozpakuj **całe** archiwum, a nie tylko plik `.exe` — uruchamianie prosto z okna ZIP-a nie działa. |
| „Gra jest teraz uruchomiona” | Zamknij grę całkowicie (także launcher) i naciśnij Enter. |
| „Plik gry jest zablokowany” | Zamknij grę, Steam (jeśli właśnie aktualizuje grę) i programy do modów. |
| Instalator nie znajduje gry | Przeciągnij do jego okna plik gry (`VtM … of New York.exe`) i naciśnij Enter. W Steamie: prawy przycisk na grze → *Zarządzaj* → *Przeglądaj pliki lokalne*. |
| W grze nie ma języka „Polski” | Uruchom instalator jeszcze raz i sprawdź, czy kończy się napisem **GOTOWE**. |
| **Reckoning:** pierwsze uruchomienie trwa długo | To normalne — przy pierwszym starcie po instalacji BepInEx przygotowuje pliki (do ok. minuty czarnego ekranu). Kolejne starty są zwykłe. |
| **Reckoning:** gra uruchamia się dwa razy | Uruchom instalator jeszcze raz (odtworzy plik `steam_appid.txt`, który kasuje weryfikacja plików w Steamie). |

Nic nie pomaga? [Zgłoś problem](../../issues/new) i **dołącz plik `instalator-log.txt`** z folderu spolszczenia.

---

## Szczegóły dla dociekliwych

- [Coteries of New York](docs/coteries.md) — zakres, formy płciowe bohatera
- [Shadows of New York](docs/shadows.md)
- [Reckoning of New York](docs/reckoning.md) — jak działa (BepInEx), czcionki z polskimi znakami
- [Glosariusz](docs/glosariusz.md) — wspólna terminologia całej trylogii
- [Dla tłumaczy i programistów](docs/dla-tworcow.md) — budowanie paczek, testy instalatora

## Prawa i licencje

To fanowski projekt, **niezwiązany** z Draw Distance, Paradox Interactive ani World of Darkness.
*Vampire: The Masquerade* i powiązane znaki należą do Paradox Interactive AB. Do korzystania ze spolszczenia potrzebna jest legalna kopia gry. Repozytorium nie zawiera plików gry ani jej oryginalnych tekstów — tylko polskie tłumaczenie i narzędzie, które wprowadza je do zainstalowanej gry.

Licencje: zob. [LICENSE.md](LICENSE.md). Paczki zawierają komponenty zewnętrzne (BepInEx, czcionka Vollkorn, AssetsTools.NET, Mono.Cecil) — ich licencje są w pliku `LICENCJE.txt` w każdej paczce.

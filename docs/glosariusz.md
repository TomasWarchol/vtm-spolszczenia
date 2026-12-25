# Glosariusz MASTER — polska lokalizacja Vampire: The Masquerade

Wspólne źródło prawdy dla **Coteries of New York**, **Shadows of New York** i
**Reckoning of New York**. Powstał ze scalenia:

- `archive/Glosariusz_stary_era_coteries.md` (stary glosariusz, era Coteries),
- `Coteries_PL_V2_Master/installer/editor_sources/04_SLOWNIK_UI_QUESTY.tsv` (62 hasła),
- `Shadows_progress/ShadowsDictionaryDatabaseTranslations.tsv` (59 haseł),
- `translation_work/reckoning_of_new_york/worksets/glossary_working.csv` (82 hasła),
- `translation_work/reckoning_of_new_york/notes/glossary_review_queue.md` (decyzje lokalne),
- pomiaru faktycznego użycia terminów w korpusach wszystkich trzech gier.

**To jest jedyne źródło prawdy dla terminologii w tym repozytorium.**
Stary `Glosariusz.md` został przeniesiony do `archive/Glosariusz_stary_era_coteries.md`
— zawiera decyzje, które nigdy nie zostały wdrożone (patrz §1), i jest materiałem
wyłącznie historycznym.

---

## 0. Hierarchia źródeł

1. Ten glosariusz.
2. `notes/DO_WERYFIKACJI.csv` — hasła w trakcie rozstrzygania (nie są jeszcze wiążące).
3. Reguły lokalne gry (np. `reckoning_of_new_york/notes/translation_rules.md`) — tylko
   dla spraw specyficznych dla danej gry, nigdy wbrew temu dokumentowi.

Nowy termin lore, który wraca w więcej niż jednym miejscu, **musi** trafić do
`DO_WERYFIKACJI.csv`, zanim zostanie użyty w dwóch różnych wariantach.

### Zasada jednego źródła

Żaden inny plik nie definiuje terminów — pozostałe dokumenty i narzędzia mają
**odsyłać** tutaj, nigdy powtarzać listy odpowiedników u siebie. Zduplikowana lista
zawsze prędzej czy później rozjedzie się z tą.

Pliki, które świadomie z tego korzystają:

| Plik | Rola |
|:---|:---|
| `instructions/INSTRUKCJE_TLUMACZENIA.md` | zasady stylu i pracy, bez własnej listy terminów |
| `translation_work/reckoning_of_new_york/notes/translation_rules.md` | tylko reguły specyficzne dla Reckoning |
| `tools/validate_reckoning_worksets.py` | egzekwuje §9 i §10 (`FORBIDDEN`) |
| `Coteries_PL_V2_Master_selfcontained/installer/editor_sources/generate_reports.py` | audyt Coteries wg tego dokumentu |
| `dist/.../WampirPL/dane/Glosariusz.md` | kopia wysyłana z instalatorem Reckoning |

Kopia w `dist/` powstaje przy budowaniu paczki. Po zmianie tego pliku trzeba ją
odświeżyć, inaczej gracz dostanie nieaktualny wykaz.

Historyczne audyty kapitalizacji (`AUDYT_TAGI_WIELKIE_LITERY*.md`,
`AUDYT_ENTRY_MENU_SHADOWS_FULL.md`) zostają jako materiał źródłowy, ale **nie są
wiążące** — to z nich pochodzi odrzucona decyzja o zapisie małą literą (§1).

---

## 1. Kapitalizacja — korekta wcześniejszej decyzji

Stary `Glosariusz.md` (audyt 24.04.2026) nakazywał zapis małą literą:
`spokrewnieni`, `maskarada`, `camarilla`, `elizjum`, `tradycje`, `koteria`.

**Ta decyzja nigdy nie została wdrożona w żadnej z trzech gier.** Pomiar korpusów:

| Termin | Coteries | Shadows | Reckoning |
|:---|:---|:---|:---|
| Spokrewnieni | 45× wielką, 0× małą | wielką | 18× wielką, 0× małą |
| Maskarada | 17× wielką, 0× małą | wielką | 5× wielką, 0× małą |
| Elizjum | 42× wielką, 0× małą | wielką | 35× wielką, 0× małą |
| Camarilla | 134× wielką | wielką | 13× wielką |

**Decyzja: obowiązuje zapis wielką literą** dla terminów nazwanych — zgodnie z tym,
co realnie stoi w plikach. Wymuszanie małej litery oznaczałoby przepisanie ok. 300
wystąpień w trzech grach bez zysku dla gracza.

Reguła szczegółowa:

- Termin użyty **nazwowo** (nazwa własna, tytuł, nazwany koncept świata) → wielka litera.
- Ten sam termin użyty **opisowo** → mała litera.
  - `Bestia się obudziła.` (nazwany koncept) / `warczał jak bestia` (porównanie)
  - `Książę Nowego Jorku` (tytuł) / `dawno tu nie było księcia` (rzeczownik pospolity)
- Kapitalizacja śledzi oryginał. Jeśli angielski rozróżnia `The Beast` i `a beast`,
  polski też ma rozróżniać.

---

## 2. Pojęcia podstawowe i lore

| Angielski | Polski | Uwagi |
|:---|:---|:---|
| Vampire | wampir | Rzeczownik pospolity, małą literą. |
| Kindred | Spokrewnieni | |
| Kine | Śmiertelnicy | |
| The Masquerade | Maskarada | |
| The Embrace | **Przeistoczenie** | Ujednolicone. Reckoning miał `Objęcie` — do poprawy. |
| The Kiss | Pocałunek | Nie mylić z `The Embrace`. |
| Sire | Stwórca | Bez osobnej formy żeńskiej. |
| Childe | Potomek | Bez osobnej formy żeńskiej. |
| The Progeny | Potomstwo | |
| Fledgling | **Żółtodziób** / **Żółtodziobka** | Zatwierdzone 01.08.2026. Nie `Pisklę` — do poprawy w Shadows i Reckoning. **Forma żeńska obowiązkowa, gdy słowo określa protagonistę**: w Coteries gra wybiera pole `pl[Male]`/`pl[Female]` po klanie (Ventrue = kobieta). Wołacz: `żółtodziobie` / `żółtodziobko`. Nie `żółtodziobku`. **Od 1.1.0 we wszystkich trzech grach: `żółtodziób` dla obu płci** (24.12.2026). |
| Neonate | **Neonata** | Ujednolicone. Coteries miał `Nowicjusz` — do poprawy. |
| Ancilla / Ancillae | Ancilla / Ancillae | Zostaje w oryginale. |
| Elder | Starszy | |
| Methuselah | Matuzalem | |
| Antediluvians | **Przedpotopowi** | Ujednolicone. Reckoning miał `Przedpotopowcy` — do poprawy. |
| Caine | Kain | |
| Clan | Klan | |
| Bloodline | Linia Krwi | |
| Lineage | Rodowód | Nie mieszać z `Linia Krwi` ani `pochodzeniem`. |
| Generation | **Generacja** | Ujednolicone. Coteries miał `Pokolenie` — do poprawy. |
| Blood | krew | |
| Vitae | Vitae | Zostaje w oryginale, nieodmienne. |
| The Beast | Bestia | |
| The Hunger | Głód | |
| Humanity | człowieczeństwo | |
| Torpor | Torpor | |
| Final Death | Ostateczna Śmierć | Obie części wielką literą. |
| Blood Hunt | Krwawe Łowy | |
| Blood Bond | Więź Krwi | |
| Blood Bound | związany Więzią Krwi | Forma opisowa, nie osobny termin. |
| Diablerie | **Diablerie** | Nieodmienne. Reckoning miał `Diableria` — do poprawy. |
| Haven | Schronienie | Nie zastępować `azylem`. |
| Vessel | **Żywiciel** | Shadows miał `Naczynie` — do poprawy. |
| Ghoul | Ghul | |
| Famulus | Famulus | |
| Retainer | Sługus | |
| Thin-blood / Thin-bloods | Cienkokrwisty / Cienkokrwiści | |
| Duskborn | Cienkokrwisty | Ten sam termin bazowy co `Thin-blood`. Nie `Zrodzeni o zmierzchu`. |
| Caitiff | **Caitiff** | Nieodmienne. W plikach Reckoning jest też `Kaitiff` (5×) — do poprawy. |
| Stray | Bezpański | Od 1.1.0. „Bezklanowiec” gracz czytał jak Pariasa. |
| Touchstone | Probierz | Zastępuje `kotwicę`. |
| Resonance | Rezonans | |
| Book of Nod | Księga Nod | |
| Noddism | Noddyzm | |
| Sect | Sekta | |
| Week of Nightmares | Tydzień Koszmarów | |
| The Second Inquisition | Druga Inkwizycja | |
| FIRSTLIGHT | FIRSTLIGHT | Zostaje w oryginale. Nie `Pierwsze Światło`. |

---

## 3. Klany i rodowody

Nazwy klanów **zostają w oryginale i są nieodmienne**: `Brujah`, `Gangrel`,
`Malkavian`, `Nosferatu`, `Toreador`, `Tremere`, `Ventrue`, `Lasombra`, `Tzimisce`,
`Ravnos`, `Banu Haqim`, `Salubri`, `Hecata`, `Setite`.

| Angielski | Polski | Uwagi |
|:---|:---|:---|
| Clan Brujah | Klan Brujah | Wzorzec dla wszystkich klanów. |
| The Ministry | Ministerium | |
| Hecata | Hekata | Wyjątek — spolszczone. |
| Setite | Setyta | Spolszczone, odmienne. |
| Snake | Wąż | Przezwisko Ministerium/Setytów. |
| The Sabbat | Sabbat | |
| The Black Hand | Czarna Ręka | |
| Zapathasura | Zapathasura | Lore Ravnos, kluczowe dla Reckoning. |
| Lasombra (odmiana) | Lasombra / Lasombry / Lasombrze | Wyjątek od reguły nieodmienności — hasła glosariusza odmieniają („bezwzględność w pełni ukształtowanej Lasombry"). |

### Przydomki klanów (`Monikers:` w kompendium)

Ustalone przy tłumaczeniu haseł glosariusza. Te same formy obowiązują w dialogach.

| Klan | Przydomki PL |
|:---|:---|
| Brujah | Klan Uczonych, Motłoch, Punki, Hipsterzy, Prometeusze, Buntownicy, Królowie Filozofowie, Hellenowie |
| Banu Haqim | Klan Łowów, Zabójcy, Dzieci Haqima, Saraceni, Mediatorzy, Stróże Prawa |
| Caitiff | Bezklanowi, Panderzy, Sieroty, Śmiecie, Szumowiny, Freestylerzy |
| Gangrel | Klan Bestii, Zwierzęta, Dzicy, Barbarzyńcy, Wyrzutkowie, Wilki, Bezpańscy |
| Hecata | Klan Śmierci, Nekromanci, Hieny Cmentarne, Rodzina, Sztywniacy, Trupy, Diabelscy Spokrewnieni, Łazarzowie |
| Lasombra | Klan Nocy, Magistrowie, Strażnicy, Cienie, Mistycy Otchłani, Zdrajcy, Renegaci |
| Malkavian | Klan Księżyca, Lunatycy, Szaleńcy, Błazny, Wyrocznie, Derwisze, Wizjonerzy, Dzieci Malkava |
| Ministerium | Klan Wiary, Setyci, Wyznawcy Seta, Klan Kłamstw, Tyfoniści, Węże, Wyzwoliciele, Judaszowie |
| Nosferatu | Klan Ukrytych, Straszydła, Szczury kanałowe, Trędowaci, Roje, Strupy, Włóczędzy, Orlokowie |
| Ravnos | Szelmy, Kruki, Ryzykanci, Nawiedzeni |
| Salubri | Cyklopi, Złodzieje Dusz, Dadżdżalowie, Potomstwo Saulota |
| Toreador | Klan Diw, Degeneraci, Artyści, Nierządnice, Hedoniści, Sensualiści, Arikelici |
| Tremere | Złamany Klan, Uzurpatorzy, Czarnoksiężnicy, Hermetycy, Taumaturdzy, Przestępcy, Magowie Krwi |
| Tzimisce | Smoki, Stary Klan, Wojewodowie, Stokerzy |
| Ventrue | Klan Królów, Błękitnokrwiści, Tyrani, Wodzowie, Patrycjusze, Borgiowie |
| cienkokrwiści | Zmierzchorodni, Merkurianie, Młodzi, Odpad, Kameleony, Poronienia |
| Sabbat | Miecz Kaina, Czarna Ręka |

`Duskborn` jako **termin** to zawsze `Cienkokrwisty` (§2). Na liście przydomków
cienkokrwistych stoi `Zmierzchorodni` — inaczej hasło odsyłałoby samo do siebie,
a zakazany wariant `Zrodzeni o zmierzchu` pozostaje zakazany.

---

## 4. Dyscypliny i moce

Dyscypliny zapisujemy **małą literą** (to nazwy umiejętności, nie tytuły),
chyba że stoją jako etykieta w UI.

| Angielski | Polski |
|:---|:---|
| Auspex | nadwrażliwość |
| Animalism | animalizm |
| Celerity | przyspieszenie |
| Dominate | dominacja |
| Fortitude | odporność |
| Obfuscate | niewidoczność |
| Potence | potencja |
| Presence | prezencja |
| Protean | transformacja |
| Blood Sorcery | magia krwi |
| Oblivion | niepamięć |
| Thaumaturgy | Taumaturgia |
| Chimerstry | chimeria |
| Vicissitude | zniekształcenie |
| Melpominee | melpomena |

Nazwy konkretnych mocy (wielką literą, bo to nazwy własne zdolności):

| Angielski | Polski |
|:---|:---|
| Cloak of Shadows | zasłona cienia |
| Silence of Death | cisza śmierci |
| Unseen Passage | niewidoczne przejście |
| Feral Whispers | dzikie szepty |
| Daunt | odstraszanie |
| Awe | zachwyt |
| Entrancement | zauroczenie |
| Lingering Kiss | długi pocałunek |
| Unliving Hive | nieumarły rój |
| Heightened Senses | wyostrzone zmysły |
| Sense the Beast | wyczucie bestii |
| Sense the Unseen | wyczucie niewidocznego |
| Fata Morgana | fatamorgana |
| Mesmerize | mesmeryzm |
| Compel | przymuszenie |
| Dementation | obłęd |
| Atavism | atawizm |
| Reveal Temperament | ujawnienie temperamentu |

Wszystkie **małą literą** — tak robi polskie wydanie V5 (sprawdzone na ~65 nazwach
w rozdziale „Dyscypliny", bez wyjątku) — i wszystkie są **rzeczownikami**, nigdy
trybem rozkazującym. Stąd `ujawnienie temperamentu`, nie `ujawnij temperament`.

Powyższe pochodzą z polskiego podręcznika V5, poza `atawizmem` i `ujawnieniem
temperamentu`, których w podstawce nie ma — te dostosowano do jego konwencji.

⚠ `Awe` i `Entrancement` to **dwie różne moce**; wcześniej obie szły jako `zachwyt`.

### Tokeny wyboru gracza `[W NAWIASACH]`

Nazwa mocy w nawiasie kwadratowym to **widoczna etykieta wyboru gracza**, nie markup —
tłumaczy się ją i zapisuje **w całości wielkimi literami**, niezależnie od tego, jak
termin wygląda w tabeli powyżej: `[CHIMERIA]`, `[NIEUMARŁY RÓJ]`, `[WYCZUCIE BESTII]`,
`[DŁUGI POCAŁUNEK]`.

Nie ma już tokenu zostawionego po angielsku — wszystkie 21 jest przetłumaczonych.
`Fata Morgana` idzie jako **`[FATAMORGANA]`**, łącznie i małą literą w prozie:
po polsku to jedno słowo, rzeczownik pospolity.

---

## 5. Polityka, tytuły, struktury

| Angielski | Polski | Uwagi |
|:---|:---|:---|
| Camarilla | Camarilla | **Odmienne**: Camarilli / Camarillę / Camarillą. Korpus: `Camarilli` 38×, `Camarillą` 5×, `Camarillę` 4×. Wcześniejszy zapis „nieodmienne" był błędny. |
| The Ivory Tower | Wieża z Kości Słoniowej | |
| Tower | Wieża | Skrót od powyższego. |
| The Anarch Movement | **Ruch Anarchistów** | Ujednolicone. Shadows miał `Ruch Anarchów`, Reckoning `Ruch Anarchistyczny`. |
| Anarchs | Anarchiści | Nie `anarchowie`. |
| Autarkis | Autarkis | Nieodmienne. |
| Prince | Książę | Odmiana: Książę / Księcia / Księciu. |
| Primogen | Primogen | Liczba mnoga: primogeni. |
| The Primogen Council | Rada Primogenów | |
| The Council of Seven | Rada Siedmiu | |
| Sheriff | Szeryf | |
| Scourge | Czyściciel / Czyścicielka | Forma zgodna z płcią postaci. |
| Hound | Ogar | |
| Harpy | Harpia | |
| Archon | Archont | |
| Regent | Regent | |
| Baron | Baron | |
| Elysium | Elizjum | |
| Chantry | Fundacja | |
| The Pyramid | Piramida | |
| Court | Dwór | |
| Domain | Domena | |
| Traditions | Tradycje | |
| Coterie | Koteria | |
| The Accounting | Rozliczenie | Tradycja. |
| The Hospitality | Gościnność | Tradycja. |
| The Destruction | Zniszczenie | Tradycja. |
| Circulatory System | Układ Krążenia | |
| Special Affairs Division | Wydział Specjalny | |
| Hunter | Łowca | |
| Hunter Offensive | Ofensywa łowców | |
| The Culling of Thin-bloods | Rzeź cienkokrwistych | |
| The Eternal Struggle / Jyhad | Wiekuisty Konflikt | Oba klucze, jeden polski termin. |
| High Priest | arcykapłan | Sansaricq. Nie `najwyższy kapłan`. |
| High Regent | Wysoka Regentka | Aisling. Forma żeńska, bo postać jest kobietą. |
| Warlocks (Tremere) | Czarnoksiężnicy | Przydomek klanu. |
| Golconda | Golkonda | |
| True Faith | Prawdziwa Wiara | |
| Hunter cell | komórka | `cells` w opisie Łowców. |

---

## 6. Terminy specyficzne dla Reckoning

| Angielski | Polski | Uwagi |
|:---|:---|:---|
| Cryptolect | Żargon | Termin Ravnos; pojawia się też jako `wall tags`, `hobo code`. |
| Raven | Kruk | |
| The Voice | Głos | Głos wewnętrzny Padraica (kategoria `InnerVoices`). |
| Detour | **Poboczne** | Kategoria zadań w dzienniku (`Quest/CATEGORY/FO` i `/SIDE`). Nie `Zbaczka` — etykieta ma stać obok „Zadanie główne", więc musi brzmieć jak nazwa kategorii, nie jak żart. |
| Dramarilla | Dramarilla | Gra słów `drama` + `Camarilla`; zostaje bez zmian. **Odmienna jak Camarilla**: Dramarilli / Dramarillę / Dramarillą. |
| Lick | Pijawka | Slang na wampira. |
| Whelp | Smarkacz | Obelga. |
| Daystar | *do decyzji — patrz §9* | |
| Thaumaturge | Taumaturg | **Osoba.** Lm. `Taumaturdzy`. Nie mylić ze szkołą — `Thaumaturgy` → `Taumaturgia`, przysłówkowo `taumaturgicznie`. |
| Blue Blood(s) | Błękitnokrwiści | Slang na Ventrue. W przydawce przymiotnikowo: `błękitnokrwiste dupki`, `błękitnokrwista pizda`. Nie `z błękitną krwią`. |
| Cam / Cammie / Cammies | Cam / Cammie / Cammie | Slang na Camarillę; wszystkie trzy formy zostają bez tłumaczenia, lm. też `Cammie`. |
| Lingering Kiss | Długi Pocałunek | Moc; w nawiasach wyboru gracza `[DŁUGI POCAŁUNEK]`. |

---

## 7. Płeć protagonisty — reguła nadrzędna

Reckoning ma **dwoje grywalnych protagonistów o różnej płci**:

| Ścieżka | Postać | Płeć | Prefiks klucza |
|:---|:---|:---|:---|
| Kali | Kali | **żeńska** | `Dialogue/R_…` |
| Padraic | Padraic | **męska** | `Dialogue/M_…` |

Zasady:

- W ścieżce `R_` protagonistka mówi i jest opisywana **w formach żeńskich**:
  `zrobiłam`, `byłam`, `sama`, `pewna`, `gotowa`.
- W ścieżce `M_` protagonista mówi i jest opisywany **w formach męskich**:
  `zrobiłem`, `byłem`, `sam`, `pewien`, `gotów`.
- Końcówki: żeńskie `-am`, `-aś`, `-ła`; męskie `-em`, `-eś`, `-ł`.
- **Nigdy nie kopiować linii między ścieżkami `R_` i `M_` bez sprawdzenia rodzaju.**
- Wołacz do protagonisty: `żółtodziobie` (m.) / `żółtodziobko` (ż.); od 1.1.0 `żółtodziobie` dla obu płci.
  Nie używać `żółtodziobku` ani `żółtodzióbku`.

### Prefiks klucza nie zawsze mówi prawdę

Dwa wyjątki, oba wykryte w trakcie prac:

**1. Sceny bez prefiksu należą do Kali.** 12 scen (`FO_1..FO_5`, `MQ_BLOODANDCIGS`,
`MQ_DREADGAME`, `MQ_LUCKBEALADY`, `MQ_PROMISEMONSTER`, `BEAST_ENDING`, `FALSE_ENDING`,
`HUNTED_ENDING`) ma klucze bez `R_`/`M_`, przez co uchodziły za wspólne. **Nie są.**
Rozstrzyga nazwa assetu w `exports/dialogue_asset_manifest.csv` — wszystkie mają
prefiks `R_`. Dla trzech zakończeń, których w manifeście nie ma, rozstrzyga francuski
(uzgadnia w rodzaju żeńskim). **W tych scenach pisze się formami żeńskimi**, nie
neutralizuje. Nie ma w grze ani jednej linii, która musiałaby obsłużyć obie postacie.

**2. Prefiks nie wskazuje narratora.** Trzy sceny `M_` (`FAREWELL`, `NADIR`,
`SYSCOLLAPSE`) narratorem mają Kali. Rozstrzyga kolumna `Speaker` plus ręczna lista
`NARRATOR_OVERRIDE` w walidatorze.

Wniosek roboczy: **przy każdej scenie bez prefiksu sprawdzić manifest assetów**,
zanim podejmie się jakąkolwiek decyzję o rodzaju.

### Druga osoba też ma rodzaj

Polski czasownik w 2. osobie odmienia się przez rodzaj, więc **NPC zwracający się do
protagonisty musi trafić w jego płeć**: Julia mówi do Kali `zawędrowałaś`, Vritra do
Pádraica `wziąłeś`. Ta klasa błędów jest równie realna jak 1. osoba i przez długi czas
nikt jej nie sprawdzał. Pilnuje jej kontrola `rodzaj-2os` w walidatorze.

Uwaga na fałszywki: Kali i Pádraic podróżują razem, więc w ścieżce Kali NPC-y stale
mówią do **Pádraica** formami męskimi — i to jest poprawne. Przed poprawką zawsze
sprawdzić w kontekście sceny, do kogo kwestia jest kierowana.

### Neutralizacja — tylko w ostateczności

Skoro treści wspólnych nie ma, neutralizacja rodzaju **nie jest już potrzebna**
i zwykle szkodzi: „Człowiek ma po dziurki w nosie" zamiast „mam po dziurki w nosie",
„Mówiło się serio" zamiast „Mówiłam serio". 49 takich linii przepisano z powrotem
na pierwszą osobę.

Gdyby jednak trafił się przypadek, w którym rodzaju naprawdę nie da się ustalić,
kolejność technik jest taka:

1. **Czas teraźniejszy zamiast przeszłego** — `byłam głodna` → `dopada mnie głód`.
2. **Rzeczownik zamiast orzeczenia imiennego** — `Byłem zbyt nieostrożny` →
   `Za dużo brawury. Za mało rozwagi.`
3. **Bezokolicznik / forma bezosobowa** — `Nie powinnam była tego robić` →
   `Nie powinno mnie tam być.`
4. **Przebudowa zdania** — ostatnia deska ratunku; nie wolno przy tym gubić tonu.

Jeśli którakolwiek brzmi sztucznie — nie neutralizować, tylko dopisać linię do
`DO_WERYFIKACJI.csv` z typem `plec`.

---

## 8. Styl i typografia

- Myślnik dialogowy: półpauza `—`, nie dywiz `-`.
- **Wielokropek: `...` (trzy kropki).** Korpus Reckoning ma 961 wystąpień `...`
  wobec 20 `…`. Typograficznie poprawniejszy byłby `…`, ale spójność 7500 linii
  jest ważniejsza niż zamiana, której gracz nie zauważy.
- **Cudzysłowy: `"tekst"`.** Tak samo — 255 wystąpień wobec 80 `„tekst"`.
  Jeśli kiedyś robić przejście typograficzne, to jednym skryptem po całym
  projekcie, nie po jednej scenie.
- Kodowanie: UTF-8 bez BOM.
- **Znaczniki nie podlegają tłumaczeniu i muszą przetrwać w komplecie**:
  `<i>`, `<b>`, `<color=…>`, `<gradient="VoiceColorGrad">`, `{0}`, `[gracz]`.
  Liczba i kolejność znaczników w polskim musi się zgadzać z angielskim.
- Rejestr: jeśli oryginał jest wulgarny, polski też. Nie łagodzić i nie podbijać.
- Nie kalkować składni angielskiej. Zdanie ma brzmieć jak napisane po polsku.

---

## 9. Do rozstrzygnięcia

Pozycje wymagające decyzji człowieka. Do czasu decyzji **nie wprowadzać** żadnego
z wariantów masowo.

| Termin | Warianty w plikach | Rekomendacja | Dlaczego sporne |
|:---|:---|:---|:---|
| **Daystar** | brak | — | |
| **Hospitality** | `Gościnność` | zatwierdzić | Tradycja — sprawdzić spójność z pozostałymi. |
| **Special Affairs Division** | `Wydział Specjalny` | zatwierdzić | |
| **Boogeyman** | `straszak`, `Baba Jaga` | — | Dwa zupełnie różne rejestry. |
| **Moonies** | brak | — | Przezwisko Malkavian. |
| **Awe / Entrancement** | oba jako `ZACHWYT` | `ZACHWYT` / `OCZAROWANIE` | Dwie różne moce Prezencji pod jednym polskim tokenem — gracz ich nie odróżni w wyborze. `AWE` 5×, `ENTRANCEMENT` 1×. |
| **Reveal Temperament** | `UJAWNIJ TEMPERAMENT` | `UJAWNIENIE TEMPERAMENTU` | Jedyny token w trybie rozkazującym; po decyzji o `wyczucie bestii` odstaje od reszty. |

### Rozstrzygnięte 05.08.2026

| Angielski | Polski | Gdzie wprowadzone |
|:---|:---|:---|
| Lingering Kiss | Długi Pocałunek | `[DŁUGI POCAŁUNEK]`, 1 kwestia wyboru |
| Dramarilla | Dramarilla | bez zmian w tekście; odmiana jak Camarilla |
| Thaumaturge / Thaumaturgy | Taumaturg / Taumaturgia | już spójne w korpusie |
| Blue Bloods | Błękitnokrwiści | przydomki Ventrue + 4 kwestie dialogowe |
| Cam / Cammie / Cammies | Cam / Cammie / Cammie | brak wystąpień — wpis na przyszłość |
| Orloks / Sewer Rats | Orlokowie / Szczury kanałowe | przydomki Nosferatu |
| Rabble / Rebels / Outcasts | Motłoch / Buntownicy / Wyrzutkowie | przydomki Brujah i Gangrel |
| Jester / Lunatic / Leper | Błazen / Lunatyk / Trędowaty | przydomki Malkavian i Nosferatu |

---

## 10. Rejestr rozbieżności do naprawy w istniejących plikach

Znalezione pomiarem w 7537 przetłumaczonych liniach Reckoning. Wymagają
przejścia korygującego (etap 2 planu).

| Termin | Stan | Docelowo |
|:---|:---|:---|
| The Embrace | `przeistoczenie` 12×, `uścisk` 9×, `objęcie` 1× | `Przeistoczenie` |
| Caitiff | `Caitiff` 33×, `Kaitiff` 5× | `Caitiff` |
| Touchstone | `kotwica` 3×, `probierz` 0× | `Probierz` |
| Antediluvians | `Przedpotopowcy` 11×, `Przedpotopowi` 1× | `Przedpotopowi` |
| Neonate | `neonata` 6×, `nowicjusz` 1× | `Neonata` |
| Duskborn | `cienkokrwisty` 19×, `zrodzeni o zmierzchu` 1× | `Cienkokrwisty` |
| Fledgling | `żółtodziób` 8×, `pisklę` 4× (+ hasło glosariusza `Pisklę`) | `Żółtodziób` |
| Bestia / Głód / Klan | mieszana kapitalizacja | wg reguły z §1 |
| — | 92 wpisy, w których polski = angielski | przetłumaczyć |

---

*Utworzony 01.08.2026 ze scalenia trzech gier. Zmiany terminologiczne wprowadzać
tutaj, nie w plikach pochodnych.*

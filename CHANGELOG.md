# Historia zmian

## 1.1.0 — redakcja Coteries of New York

- redakcja wszystkich 71 rozmów: ponad 6 600 poprawionych kwestii (sens, płeć, styl, zgubione i nieprzetłumaczone fragmenty),
- terminologia zgodna ze spolszczeniem *Night Road*, także w leksykonie gry (np. Nowicjusz, Spokrewnienie, Diabolizm),
- 49 nowych wariantów żeńskich dla bohaterki klanu Ventrue,
- ślepe czytanie całości: ponad 700 kwestii wygładzonych po uwagach czytelników, którzy nie znali oryginału,
- „żółtodziób” jako jedna forma dla obu płci,
- wielowierszowe warianty żeńskie nie są już ucinane po pierwszym wierszu.

Shadows i Reckoning bez zmian.

## 1.0.0 — pierwsze wydanie na GitHubie

Wspólny instalator dla wszystkich trzech gier:

- jeden układ paczki: `Zainstaluj spolszczenie.exe` + folder `dane` + `Odinstaluj spolszczenie.bat`,
- wykrywanie gry: paczka w/obok katalogu gry, biblioteki Steam (wszystkie dyski), rejestr Steam i GOG,
  typowe foldery, przeciągnięcie pliku gry do okna, wybór przy kilku instalacjach,
- kontrola przed instalacją: uruchomiona gra, zablokowane pliki, uprawnienia (automatyczna prośba
  o administratora), wolne miejsce,
- instalacja zawsze startuje od oryginalnych plików — ponowna instalacja, aktualizacja spolszczenia,
  instalacja po aktualizacji gry i po weryfikacji plików w Steamie dają identyczny wynik,
- automatyczne wycofanie zmian przy błędzie i naprawa przerwanej instalacji,
- deinstalacja przywracająca grę bit w bit,
- log instalacji `instalator-log.txt`.

Poprawki względem wcześniejszych paczek:

- Shadows: okno instalatora nie znika już bez komunikatu po zakończeniu,
- Coteries: uruchomienie silnika z podfolderu nie podmienia już francuskiego zamiast dodać polski,
- Coteries: ponowna instalacja nie nadpisuje kopii zapasowej `level6` już zmienionym plikiem,
- poprawione „krzaki” w komunikatach instalatora (np. „BĹÄ„D” zamiast „BŁĄD”),
- Reckoning: nieudane przygotowanie slotu językowego nie zostawia już pluginu, który zawiesiłby grę,
- archiwa ZIP z poprawnymi ścieżkami (ukośnik `/`).

Stan tłumaczeń: Coteries 0.9.8 (audyt form płciowych 21.08.2026), Shadows 0.7.4 (audyt płci 22.08.2026),
Reckoning 99,8% (10 343 z 10 368 pozycji).

"""Scenariusze odpornosci instalatora - kazdy na swiezej KOPII gry.

  python -I scenarios.py <gra> [scenariusz ...]

Wzorcem jest S1 (czysta instalacja nowym instalatorem). Kazdy inny scenariusz
musi skonczyc sie dokladnie tymi samymi plikami gry (albo oryginalem - deinstalacja,
odmowa instalacji, wycofanie).
"""
import ctypes, json, shutil, subprocess, sys, time
from ctypes import wintypes
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))  # python -I nie dodaje katalogu skryptu
import harness as H

REPO = Path(__file__).resolve().parents[2]
PKG = REPO / "tmp/installer_tests/pkg"
OLD = {
    "coteries": (REPO / "dist/Coteries_PL_V2_2026-08-21.zip", "Coteries_PL_V2_genderfix_2026-08-21/LocalizationTool.exe"),
    "reckoning": (REPO / "dist/Reckoning_PL_V2_Master_selfcontained.zip", "Reckoning_PL_V2_Master_selfcontained/Zainstaluj spolszczenie.exe"),
}
PKGNAME = {"coteries": "Spolszczenie Coteries", "shadows": "Spolszczenie Shadows", "reckoning": "Spolszczenie Reckoning"}
# SCEN_PAKIETY=<katalog dist repozytorium> - testuj gotowe paczki wydania zamiast roboczych.
import os
if os.environ.get("SCEN_PAKIETY"):
    PKGNAME = {g: f"Spolszczenie {H.GAMES[g].replace('Vampire The Masquerade - ', '')}" for g in H.GAMES}


def pkgdir(game):
    if os.environ.get("SCEN_PAKIETY"):
        return Path(os.environ["SCEN_PAKIETY"]) / PKGNAME[game]
    return PKG / game / PKGNAME[game]
EXE = "Zainstaluj spolszczenie.exe"
MANIFEST = "spolszczenie-pl.json"
results = []
GOLD = os.environ.get("SCEN_WZORZEC", "S1")


def gdir(game, case):
    return H.game_dir(game, case)


def fresh(game, case, place=None):
    H.cmd_prepare(game, case)
    target = gdir(game, case) if place is None else place
    H.cmd_unpack(game, case, pkgdir(game), None if place is None else str(place.relative_to(gdir(game, case))))
    return target / PKGNAME[game] / EXE


def run(game, case, exe, *args):
    return H.cmd_run(game, case, exe, *args)


def check(name, ok, detail=""):
    results.append((name, ok, detail))
    print(("  OK   " if ok else "  BLAD ") + name + (f"  ({detail})" if detail else ""))


def same_as_golden(game, case):
    return H.cmd_compare(game, GOLD, case, MANIFEST) == 0


def clean(case):
    shutil.rmtree(H.WORK / case, ignore_errors=True)


def targets(game, case):
    """Pliki gry, ktore instalacja zmienia (wg wzorca S1)."""
    changed, _, _ = H.diff(game, GOLD)
    return [r for r in changed if not r.endswith(".json") or "catalog" in r]


def manifest(game, case):
    p = gdir(game, case) / MANIFEST
    return json.loads(p.read_text(encoding="utf-8")) if p.exists() else None


def lock_exclusive(path):
    k = ctypes.WinDLL("kernel32", use_last_error=True)
    k.CreateFileW.restype = wintypes.HANDLE
    h = k.CreateFileW(str(path), 0x80000000 | 0x40000000, 0, None, 3, 0, None)
    return h, k


# ------------------------------------------------------------------ scenariusze

def S1(game):
    rc = run(game, "S1", fresh(game, "S1"))
    check("S1 czysta instalacja konczy sie sukcesem", rc == 0, f"exit={rc}")
    m = manifest(game, "S1")
    check("S1 dziennik ma stan 'zainstalowane'", m is not None and m.get("stan") == "zainstalowane")
    if game in OLD:
        old = "old_rk" if game == "reckoning" else "old_ct"
        check("S1 pliki gry identyczne jak po obecnym (wydanym) instalatorze", H.cmd_compare(game, old, "S1", MANIFEST) == 0)


def R1(game):
    """Gotowa paczka wydania (np. z wycietymi kolumnami EN/FR) daje te same pliki co wzorzec."""
    rc = run(game, "R1", fresh(game, "R1"))
    check("R1 paczka wydania daje pliki identyczne jak wzorzec", rc == 0 and same_as_golden(game, "R1"), f"exit={rc}")
    clean("R1")


def S2(game):
    exe = fresh(game, "S2")
    run(game, "S2", exe)
    rc = run(game, "S2", exe)
    check("S2 ponowna instalacja (2x) daje te same pliki", rc == 0 and same_as_golden(game, "S2"), f"exit={rc}")
    clean("S2")


def S3(game):
    if game not in OLD:
        return
    H.cmd_prepare(game, "S3")
    zip_, rel = OLD[game]
    H.cmd_unpack(game, "S3", zip_)
    rc_old = run(game, "S3", gdir(game, "S3") / rel)
    H.cmd_unpack(game, "S3", pkgdir(game))
    rc = run(game, "S3", gdir(game, "S3") / PKGNAME[game] / EXE)
    check("S3 aktualizacja ze starego instalatora daje te same pliki", rc == 0 and same_as_golden(game, "S3"), f"stary={rc_old} nowy={rc}")
    clean("S3")


def restore_originals(game, case, garbage_bak=False):
    base = gdir(game, case)
    for rel in targets(game, case):
        if rel.endswith(".bak") or rel.startswith(("BepInEx", "dotnet")):
            continue
        src = H.game_dir(game) / rel
        if src.exists():
            shutil.copy2(src, base / rel)
            if garbage_bak and (base / (rel + ".bak")).exists():
                (base / (rel + ".bak")).write_bytes(b"stara wersja gry")
    if game == "reckoning":
        (base / "steam_appid.txt").unlink(missing_ok=True)


def S4(game):
    exe = fresh(game, "S4")
    run(game, "S4", exe)
    restore_originals(game, "S4")
    rc = run(game, "S4", exe)
    check("S4 po 'Sprawdz spojnosc plikow' w Steamie ponowna instalacja daje te same pliki", rc == 0 and same_as_golden(game, "S4"), f"exit={rc}")
    clean("S4")


def S5(game):
    exe = fresh(game, "S5")
    run(game, "S5", exe)
    restore_originals(game, "S5", garbage_bak=True)
    rc = run(game, "S5", exe)
    ok = rc == 0 and same_as_golden(game, "S5")
    check("S5 po aktualizacji gry nieaktualne kopie .bak sa ignorowane", ok, f"exit={rc}")
    clean("S5")


def S6(game):
    exe = fresh(game, "S6")
    run(game, "S6", exe)
    base = gdir(game, "S6")
    m = manifest(game, "S6")
    m["stan"] = "w-trakcie"
    (base / MANIFEST).write_text(json.dumps(m), encoding="utf-8")
    victim = base / sorted(r for r in targets(game, "S6") if not r.endswith(".bak") and not r.startswith(("BepInEx", "dotnet")) and "_Data" in r)[0]
    data = victim.read_bytes()
    victim.write_bytes(data[: len(data) // 2])
    rc = run(game, "S6", exe)
    check("S6 przerwana instalacja (polowa pliku, dziennik 'w-trakcie') jest naprawiana", rc == 0 and same_as_golden(game, "S6"), f"exit={rc}")
    clean("S6")


def S7(game):
    exe = fresh(game, "S7")
    run(game, "S7", exe)
    rc = run(game, "S7", exe, "--odinstaluj")
    ch, ad, rm = H.diff(game, "S7")
    check("S7 deinstalacja przywraca gre bit w bit", rc == 0 and not ch and not ad and not rm,
          f"exit={rc} zmienione={len(ch)} nowe={len(ad)} usuniete={len(rm)} {list(ch)[:2]}{list(ad)[:3]}")
    rc2 = run(game, "S7", exe, "--odinstaluj")
    check("S7 deinstalacja na czystej grze nic nie psuje", rc2 == 0 and H.diff(game, "S7") == ({}, {}, []), f"exit={rc2}")
    clean("S7")


def S8(game):
    exe = fresh(game, "S8")
    base = gdir(game, "S8")
    game_exe = next(p for p in base.glob("*.exe") if not p.name.startswith("Unity"))
    shutil.copy2(r"C:\Windows\System32\PING.EXE", game_exe)
    dummy = subprocess.Popen([str(game_exe), "-n", "60", "127.0.0.1"], stdout=subprocess.DEVNULL)
    try:
        time.sleep(1)
        rc = run(game, "S8", exe)
    finally:
        dummy.kill()
    ch, ad, _ = H.diff(game, "S8")
    ch.pop(game_exe.name, None)
    check("S8 uruchomiona gra: odmowa (kod 3), zero zmian", rc == 3 and not ch and not [a for a in ad if a != MANIFEST], f"exit={rc} zmiany={len(ch)}")
    clean("S8")


def S9(game):
    exe = fresh(game, "S9")
    victim = gdir(game, "S9") / sorted(r for r in targets(game, "S9") if "_Data" in r and not r.endswith(".bak"))[0]
    h, k = lock_exclusive(victim)
    try:
        rc = run(game, "S9", exe)
    finally:
        k.CloseHandle(h)
    ch, ad, _ = H.diff(game, "S9")
    check("S9 plik zablokowany przez inny program: odmowa, zero zmian", rc == 3 and not ch and not ad, f"exit={rc}")
    clean("S9")


def S10(game):
    H.cmd_prepare(game, "S10")
    elsewhere = H.WORK / "S10" / "Pobrane gry ąęśżź"
    H.cmd_unpack(game, "S10", pkgdir(game), "../Pobrane gry ąęśżź")
    exe = elsewhere / PKGNAME[game] / EXE
    game_exe = next(p for p in gdir(game, "S10").glob("*.exe") if not p.name.startswith("Unity"))
    rc = run(game, "S10", exe, str(game_exe))
    check("S10 paczka poza gra + przeciagniety plik .exe gry", rc == 0 and same_as_golden(game, "S10"), f"exit={rc}")
    clean("S10")


def S11(game):
    exe = fresh(game, "S11")
    shutil.rmtree(exe.parent / "dane")
    rc = run(game, "S11", exe)
    ch, ad, _ = H.diff(game, "S11")
    log = (H.WORK / "S11" / f"run_{exe.stem}.log").read_text(encoding="utf-8", errors="replace")
    check("S11 sam .exe bez folderu 'dane': czytelna odmowa, zero zmian", rc == 1 and "dane" in log and not ch, f"exit={rc}")
    clean("S11")


def S12(game):
    exe = fresh(game, "S12")
    victim = gdir(game, "S12") / sorted(r for r in targets(game, "S12") if "_Data" in r and not r.endswith(".bak"))[0]
    subprocess.run(["attrib", "+R", str(victim)], check=True)
    rc = run(game, "S12", exe)
    check("S12 plik gry tylko-do-odczytu: instalacja i tak sie udaje", rc == 0 and same_as_golden(game, "S12"), f"exit={rc}")
    clean("S12")


def S13(game):
    """Instalator wrzucony prosto do katalogu gry (bez wlasnego folderu)."""
    H.cmd_prepare(game, "S13")
    src = pkgdir(game)
    base = gdir(game, "S13")
    shutil.copy2(src / EXE, base / EXE)
    shutil.copytree(src / "dane", base / "dane")
    rc = run(game, "S13", base / EXE)
    ok = rc == 0 and H.cmd_compare(game, GOLD, "S13", MANIFEST, *[k for k in H.diff(game, "S13")[1] if k.startswith(("dane/", EXE, "instalator-log"))]) == 0
    check("S13 instalator luzem w katalogu gry (nie myli siebie z gra)", ok, f"exit={rc}")
    clean("S13")


ALL = ["S1", "S2", "S3", "S4", "S5", "S6", "S7", "S8", "S9", "S10", "S11", "S12", "S13"]

if __name__ == "__main__":
    game, *names = sys.argv[1:]
    for n in names or ALL:
        print(f"== {game} {n}")
        globals()[n](game)
    print()
    bad = [r for r in results if not r[1]]
    print(f"WYNIK {game}: {len(results) - len(bad)}/{len(results)} OK")
    for n, _, d in bad:
        print(f"  NIEZALICZONE: {n} {d}")
    sys.exit(1 if bad else 0)

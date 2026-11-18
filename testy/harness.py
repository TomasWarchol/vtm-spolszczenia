"""Harness do testow instalatorow spolszczen na KOPIACH gier.

Nigdy nie dotyka prawdziwych instalacji: wszystko dzieje sie w tmp/installer_tests.

  python -I harness.py snapshot <game>                 # hashe czystej kopii (raz)
  python -I harness.py prepare  <game> <case>          # swieza kopia czystej gry
  python -I harness.py unpack   <game> <case> <zip|dir> [subdir]   # paczka do katalogu gry
  python -I harness.py run      <game> <case> <exe> [args...]      # instalator bez interakcji
  python -I harness.py diff     <game> <case> [--json out]         # co sie zmienilo vs czysta gra
  python -I harness.py compare  <game> <caseA> <caseB>             # czy dwie instalacje daly te same pliki
"""
import hashlib, json, os, shutil, subprocess, sys, zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2] / "tmp" / "installer_tests"
PRISTINE = ROOT / "pristine"
WORK = ROOT / "work"
GAMES = {
    "coteries": "Vampire The Masquerade - Coteries of New York",
    "shadows": "Vampire The Masquerade - Shadows of New York",
    "reckoning": "Vampire The Masquerade - Reckoning of New York",
}
# katalogi paczek wewnatrz kopii gry - nie licza sie jako zmiany w grze
PACKAGE_DIR_HINTS = ("_PL", "Spolszczenie", "spolszczenie", "Wampir", "pakiet")


def game_dir(game, case=None):
    return (PRISTINE if case is None else WORK / case) / GAMES[game]


def sha1(p):
    h = hashlib.sha1()
    with open(p, "rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def walk(base, skip_packages=True):
    out = {}
    for dp, dn, fn in os.walk(base):
        rel_dir = Path(dp).relative_to(base)
        if skip_packages and len(rel_dir.parts) == 0:
            dn[:] = [d for d in dn if not any(h in d for h in PACKAGE_DIR_HINTS)]
        for f in fn:
            p = Path(dp) / f
            st = p.stat()
            out[str(p.relative_to(base)).replace("\\", "/")] = (st.st_size, int(st.st_mtime))
    return out


def snapshot_path(game):
    return ROOT / f"pristine_{game}.json"


def cmd_snapshot(game):
    base = game_dir(game)
    files = walk(base, skip_packages=False)
    data = {rel: {"size": s, "mtime": m, "sha1": sha1(base / rel)} for rel, (s, m) in files.items()}
    snapshot_path(game).write_text(json.dumps(data, indent=0), encoding="utf-8")
    print(f"{game}: {len(data)} plikow")


def cmd_prepare(game, case):
    dst = game_dir(game, case)
    if dst.parent.exists():
        shutil.rmtree(dst.parent)
    dst.parent.mkdir(parents=True)
    rc = subprocess.run(["robocopy", str(game_dir(game)), str(dst), "/E", "/NFL", "/NDL", "/NJH", "/NJS", "/NP"],
                        capture_output=True).returncode
    if rc >= 8:
        sys.exit(f"robocopy rc={rc}")
    print(dst)


def cmd_unpack(game, case, src, subdir=None):
    dst = game_dir(game, case) if subdir is None else game_dir(game, case) / subdir
    dst.mkdir(parents=True, exist_ok=True)
    src = Path(src)
    if src.is_dir():
        shutil.copytree(src, dst / src.name, dirs_exist_ok=True)
        print(dst / src.name)
    else:
        with zipfile.ZipFile(src) as z:
            for info in z.infolist():
                name = info.filename.replace("\\", "/")
                target = dst / name
                if name.endswith("/"):
                    target.mkdir(parents=True, exist_ok=True)
                    continue
                target.parent.mkdir(parents=True, exist_ok=True)
                with z.open(info) as s, open(target, "wb") as d:
                    shutil.copyfileobj(s, d)
        print(dst)


def cmd_run(game, case, exe, *args, cwd=None, timeout=1800):
    exe = Path(exe)
    log = WORK / case / f"run_{exe.stem}.log"
    with open(log, "wb") as out:
        p = subprocess.run([str(exe), *args], cwd=cwd or exe.parent, stdin=subprocess.DEVNULL,
                           stdout=out, stderr=subprocess.STDOUT, timeout=timeout)
    print(f"exit={p.returncode} log={log}")
    return p.returncode


def diff(game, case):
    snap = json.loads(snapshot_path(game).read_text(encoding="utf-8"))
    base = game_dir(game, case)
    now = walk(base)
    changed, added, removed = {}, {}, []
    for rel, (size, mtime) in now.items():
        if rel not in snap:
            added[rel] = sha1(base / rel)
            continue
        s = snap[rel]
        if s["size"] != size or s["mtime"] != mtime:
            h = sha1(base / rel)
            if h != s["sha1"]:
                changed[rel] = h
    for rel in snap:
        if rel not in now:
            removed.append(rel)
    return changed, added, removed


def cmd_diff(game, case, *rest):
    changed, added, removed = diff(game, case)
    for k, v in sorted(changed.items()):
        print(f"  ZMIENIONY {k}  {v[:10]}")
    for k, v in sorted(added.items()):
        print(f"  NOWY      {k}  {v[:10]}")
    for k in sorted(removed):
        print(f"  USUNIETY  {k}")
    print(f"zmienione={len(changed)} nowe={len(added)} usuniete={len(removed)}")
    if rest and rest[0] == "--json":
        Path(rest[1]).write_text(json.dumps({"changed": changed, "added": added, "removed": removed}, indent=1), encoding="utf-8")


def cmd_compare(game, a, b, *ignore):
    ca, aa, ra = diff(game, a)
    cb, ab, rb = diff(game, b)
    ign = set(ignore)
    keys = (set(ca) | set(cb) | set(aa) | set(ab)) - ign
    bad = 0
    for k in sorted(keys):
        va = ca.get(k) or aa.get(k)
        vb = cb.get(k) or ab.get(k)
        if va != vb:
            bad += 1
            print(f"  ROZNICA {k}: {a}={str(va)[:10]} {b}={str(vb)[:10]}")
    if sorted(ra) != sorted(rb):
        bad += 1
        print(f"  ROZNE USUNIECIA {ra} vs {rb}")
    print("IDENTYCZNE" if bad == 0 else f"ROZNIC: {bad}")
    return bad


if __name__ == "__main__":
    c, *a = sys.argv[1:]
    r = {"snapshot": cmd_snapshot, "prepare": cmd_prepare, "unpack": cmd_unpack, "run": cmd_run,
         "diff": cmd_diff, "compare": cmd_compare}[c](*a)
    sys.exit(r if isinstance(r, int) else 0)

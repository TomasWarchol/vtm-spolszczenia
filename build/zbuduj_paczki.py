"""Buduje gotowe paczki spolszczen do wydania na GitHubie.

    python build/zbuduj_paczki.py --wersja 1.0.0

Wynik w dist/:
    Spolszczenie-Coteries-of-New-York-<wersja>.zip
    Spolszczenie-Shadows-of-New-York-<wersja>.zip
    Spolszczenie-Reckoning-of-New-York-<wersja>.zip
    SHA256SUMS.txt

Wymaga: .NET SDK 8+ (dotnet), Python 3.10+. Wszystko inne jest w repozytorium.
"""
import argparse, datetime, hashlib, shutil, subprocess, sys, zipfile
from pathlib import Path

REPO = Path(__file__).resolve().parents[1]
DIST = REPO / "dist"

GAMES = {
    "coteries": {
        "folder": "Spolszczenie Coteries of New York",
        "zip": "Spolszczenie-Coteries-of-New-York",
        "title": "Vampire: The Masquerade - Coteries of New York",
        "payload": "coteries",
        "extra": [],
    },
    "shadows": {
        "folder": "Spolszczenie Shadows of New York",
        "zip": "Spolszczenie-Shadows-of-New-York",
        "title": "Vampire: The Masquerade - Shadows of New York",
        "payload": "shadows",
        "extra": [],
    },
    "reckoning": {
        "folder": "Spolszczenie Reckoning of New York",
        "zip": "Spolszczenie-Reckoning-of-New-York",
        "title": "Vampire: The Masquerade - Reckoning of New York",
        "payload": "reckoning_of_new_york",
        "extra": ["plugin", "fonts"],
    },
}


def publish_exe(out: Path) -> Path:
    if out.exists():
        shutil.rmtree(out)
    cmd = ["dotnet", "publish", str(REPO / "instalator/LocalizationTool/LocalizationTool.csproj"),
           "-c", "Release", "-r", "win-x64", "--self-contained", "true",
           "-p:PublishSingleFile=true", "-p:IncludeNativeLibrariesForSelfExtract=true",
           "-p:DebugType=None", "-o", str(out), "-v", "q", "--nologo"]
    subprocess.run(cmd, check=True)
    return out / "LocalizationTool.exe"


def copytree(src: Path, dst: Path):
    shutil.copytree(src, dst, ignore=shutil.ignore_patterns("*.bak*", "backup", "old", "__pycache__"))


def build_game(key: str, cfg: dict, exe: Path, version: str) -> Path:
    pkg = DIST / cfg["folder"]
    if pkg.exists():
        shutil.rmtree(pkg)
    dane = pkg / "dane"
    (dane / ".tools" / "uabea").mkdir(parents=True)

    shutil.copy2(exe, pkg / "Zainstaluj spolszczenie.exe")
    shutil.copy2(REPO / "zasoby/paczka/Odinstaluj spolszczenie.bat", pkg / "Odinstaluj spolszczenie.bat")
    shutil.copy2(REPO / f"zasoby/paczka/CZYTAJ-MNIE-{key}.txt", pkg / "CZYTAJ MNIE.txt")
    shutil.copy2(REPO / "zasoby/paczka/LICENCJE.txt", pkg / "LICENCJE.txt")

    shutil.copy2(REPO / "instalator/lib/classdata.tpk", dane / ".tools/uabea/classdata.tpk")
    copytree(REPO / "tlumaczenia" / key, dane / "translation_work" / cfg["payload"])
    if "plugin" in cfg["extra"]:
        (dane / "plugin").mkdir()
        shutil.copy2(REPO / "zasoby/reckoning/ReckoningPlPlugin.dll", dane / "plugin")
        shutil.copy2(REPO / "zasoby/reckoning/BepInEx_IL2CPP.zip", dane / "plugin")
    if "fonts" in cfg["extra"]:
        copytree(REPO / "zasoby/reckoning/fonts", dane / "fonts")

    stamp = datetime.date.today().isoformat()
    (dane / "wersja.txt").write_text(f"Spolszczenie {version} ({stamp})", encoding="utf-8")
    return pkg


def zip_dir(src: Path, zip_path: Path):
    # Sciezki z ukosnikiem "/" - archiwa robione przez Compress-Archive w Windows
    # PowerShell 5 maja "\" i niektore programy rozpakowuja je w jeden plaski katalog.
    if zip_path.exists():
        zip_path.unlink()
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED, compresslevel=9) as z:
        for p in sorted(src.rglob("*")):
            arc = p.relative_to(src.parent).as_posix()
            if p.is_dir():
                z.writestr(arc + "/", "")
            else:
                z.write(p, arc)


def sha256(p: Path) -> str:
    h = hashlib.sha256()
    with open(p, "rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--wersja", required=True)
    ap.add_argument("--tylko", choices=list(GAMES), nargs="*")
    a = ap.parse_args()

    DIST.mkdir(exist_ok=True)
    exe = publish_exe(DIST / "_exe")
    sums = []
    for key, cfg in GAMES.items():
        if a.tylko and key not in a.tylko:
            continue
        pkg = build_game(key, cfg, exe, a.wersja)
        z = DIST / f"{cfg['zip']}-{a.wersja}.zip"
        zip_dir(pkg, z)
        sums.append(f"{sha256(z)}  {z.name}")
        print(f"{z.name}: {z.stat().st_size / 1048576:.1f} MB")
    (DIST / "SHA256SUMS.txt").write_text("\n".join(sums) + "\n", encoding="utf-8")
    shutil.rmtree(DIST / "_exe", ignore_errors=True)
    print("\n".join(sums))


if __name__ == "__main__":
    sys.exit(main())

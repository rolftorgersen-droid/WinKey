"""Builds the download page for rolfit.se/program/winkey/.

Usage: python installer/web/make_site.py <installer.exe> <output folder>

Writes index.html, version.json and winkey-icon.png. The version comes from
Directory.Build.props and the texts from CHANGELOG.md (newest version first).
"""
import datetime
import hashlib
import html
import json
import re
import shutil
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PAGE = "https://rolfit.se/program/winkey/"


def read_version() -> str:
    m = re.search(r"<Version>([^<]+)</Version>", (ROOT / "Directory.Build.props").read_text(encoding="utf-8"))
    if not m:
        sys.exit("Version saknas i Directory.Build.props")
    return m.group(1).strip()


def read_changelog():
    """[(version, title, date, body_markdown)] newest first."""
    text = (ROOT / "CHANGELOG.md").read_text(encoding="utf-8")
    parts = re.split(r"^## ", text, flags=re.M)[1:]
    out = []
    for p in parts:
        head, _, body = p.partition("\n")
        m = re.match(r"(\S+)\s*[–-]\s*(.*?)\s*\((\d{4}-\d{2}-\d{2})\)\s*$", head.strip())
        if not m:
            sys.exit(f"Felaktig rubrik i CHANGELOG.md: {head!r}")
        out.append((m.group(1), m.group(2), m.group(3), body.strip()))
    return out


def inline(s: str) -> str:
    s = html.escape(s, quote=False)
    s = re.sub(r"\*\*(.+?)\*\*", r"<strong>\1</strong>", s)
    s = re.sub(r"\*(.+?)\*", r"<em>\1</em>", s)
    s = re.sub(r"`(.+?)`", r"<code>\1</code>", s)
    return s


def md_to_html(md: str) -> str:
    out, in_list = [], False
    for line in md.splitlines():
        line = line.rstrip()
        if line.startswith("- "):
            if not in_list:
                out.append("<ul>")
                in_list = True
            out.append(f"<li>{inline(line[2:])}</li>")
            continue
        if in_list:
            out.append("</ul>")
            in_list = False
        if line.startswith("### "):
            out.append(f"<h3>{inline(line[4:])}</h3>")
        elif line:
            out.append(f"<p>{inline(line)}</p>")
    if in_list:
        out.append("</ul>")
    return "".join(out)


def md_to_text(md: str) -> str:
    """Plain text for the update dialog in the program."""
    lines = []
    for line in md.splitlines():
        line = re.sub(r"\*\*(.+?)\*\*|\*(.+?)\*|`(.+?)`", lambda m: next(g for g in m.groups() if g), line.rstrip())
        if line.startswith("### "):
            if lines and lines[-1] != "":
                lines.append("")
            lines.append(line[4:])
        else:
            lines.append(line)
    return "\n".join(lines).strip()


def main():
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    exe, out = Path(sys.argv[1]), Path(sys.argv[2])
    out.mkdir(parents=True, exist_ok=True)
    version = read_version()
    log = read_changelog()
    if log[0][0] != version:
        sys.exit(f"Översta versionen i CHANGELOG.md ({log[0][0]}) är inte samma som Directory.Build.props ({version}).")
    _, title, date, body = log[0]
    data = exe.read_bytes()
    size_mb = round(len(data) / 1024 / 1024)

    manifest = {
        "version": version,
        "url": PAGE + exe.name,
        "notes": md_to_text(body),
        "page": PAGE,
        "date": date,
        "sha256": hashlib.sha256(data).hexdigest().upper(),
    }
    (out / "version.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
    shutil.copyfile(ROOT / "src" / "WinKey" / "Assets" / "logo.png", out / "winkey-icon.png")

    history = "".join(
        f"<details><summary>Version {html.escape(v)} – {html.escape(t)}<small>{d}</small></summary>{md_to_html(b)}</details>"
        for v, t, d, b in log[1:]
    )
    history_section = f'<section class="card"><h2>Tidigare versioner</h2>{history}</section>' if history else ""
    template = (Path(__file__).parent / "template.html").read_text(encoding="utf-8")
    page = (template
            .replace("{{VERSION}}", html.escape(version))
            .replace("{{TITLE}}", html.escape(title))
            .replace("{{DATE}}", date)
            .replace("{{SIZE}}", f"{size_mb} MB")
            .replace("{{FILE}}", html.escape(exe.name))
            .replace("{{NOTES}}", md_to_html(body))
            .replace("{{HISTORY}}", history_section)
            .replace("{{YEAR}}", str(datetime.date.today().year)))
    (out / "index.html").write_text(page, encoding="utf-8")
    print(f"Sida för version {version} ({size_mb} MB) skapad i {out}")


if __name__ == "__main__":
    main()

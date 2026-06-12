import argparse
import os
import subprocess
import sys


def main() -> int:
    parser = argparse.ArgumentParser(
        description="Invoke install_singlehand_shortcuts.bat from Python"
    )
    parser.add_argument(
        "mode",
        nargs="?",
        default="ll",
        choices=["ll", "rr"],
        help="ll=left mode (default), rr=right mode",
    )
    parser.add_argument("--pgp", default="", help="Optional explicit acad.pgp path")
    parser.add_argument("--support", default="", help="Optional explicit Support path")

    args = parser.parse_args()

    script_dir = os.path.dirname(os.path.abspath(__file__))
    bat_path = os.path.abspath(os.path.join(script_dir, "..", "install_singlehand_shortcuts.bat"))

    mode_arg = "-rr" if args.mode == "rr" else "-ll"
    cmd = ["cmd.exe", "/c", bat_path, mode_arg]

    if args.pgp:
        cmd.extend(["--pgp", args.pgp])
    if args.support:
        cmd.extend(["--support", args.support])

    print("Running:", " ".join(cmd))
    result = subprocess.run(cmd, check=False)
    return result.returncode


if __name__ == "__main__":
    sys.exit(main())

#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""逐个编译 Samples/CaseNNN，汇总失败项（供移植期排查用）。"""
import os
import re
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SAMPLES = os.path.join(ROOT, "Samples")


def build(num, jobs=1):
    proj = os.path.join(SAMPLES, f"Case{num}", f"Case{num}.csproj")
    r = subprocess.run(
        ["dotnet", "build", "-c", "Release", proj, "-v", "q", "--nologo"],
        capture_output=True, text=True, encoding="utf-8", errors="replace")
    if r.returncode == 0:
        return num, []
    errs = [ln.strip() for ln in (r.stdout + r.stderr).splitlines()
            if re.search(r"error [A-Z]+\d+", ln)]
    return num, errs


def main():
    nums = sys.argv[1:] or sorted(
        d[4:] for d in os.listdir(SAMPLES) if d.startswith("Case") and d[4:].isdigit())
    bad = {}
    with ThreadPoolExecutor(max_workers=4) as ex:
        for num, errs in ex.map(build, nums):
            if errs:
                bad[num] = errs
                print(f"[FAIL] {num}: {errs[0][:160]}")
    print(f"\n合计 {len(nums)}，失败 {len(bad)}")
    for num, errs in sorted(bad.items()):
        print(f"--- {num} ---")
        for e in errs[:4]:
            print("   ", e[:200])


if __name__ == "__main__":
    main()

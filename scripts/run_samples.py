"""逐个运行 Samples/CaseNNN，把输出存到 out/CaseNNN.txt，并报告异常退出/超时。"""
import os
import re
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SAMPLES = os.path.join(ROOT, "Samples")
OUT = os.path.join(ROOT, "out")
TIMEOUT = int(os.environ.get("RUN_TIMEOUT", "180"))

# 交互式题目（Console.ReadLine / ReadKey）需要投喂输入或直接跳过
NEEDS_INPUT = {}


def run(num, jobs=1):
    dll = os.path.join(SAMPLES, f"Case{num}", "bin", "Release", "net10.0-windows", f"Sample{num}.dll")
    if not os.path.exists(dll):
        return num, "MISSING", "", 0.0
    try:
        r = subprocess.run(
            ["dotnet", dll],
            cwd=os.path.dirname(dll),
            capture_output=True,
            timeout=TIMEOUT,
            input="".encode("utf-8"),
        )
    except subprocess.TimeoutExpired as e:
        got = (e.stdout or b"")[:400].decode("utf-8", "replace")
        return num, "TIMEOUT", got, float(TIMEOUT)
    out = r.stdout.decode("utf-8", "replace")
    err = r.stderr.decode("utf-8", "replace")
    with open(os.path.join(OUT, f"Case{num}.txt"), "w", encoding="utf-8") as f:
        f.write(out)
        if err.strip():
            f.write("\n---- STDERR ----\n" + err)
    status = "OK" if r.returncode == 0 and not err.strip() else f"FAIL({r.returncode})"
    return num, status, (out or err)[-400:], 0.0


def main():
    os.makedirs(OUT, exist_ok=True)
    nums = sys.argv[1:] or sorted(
        n[4:] for n in os.listdir(SAMPLES) if re.fullmatch(r"Case\d{3}", n))
    bad = []
    with ThreadPoolExecutor(max_workers=4) as ex:
        for num, status, tail, _ in ex.map(run, nums):
            if status != "OK":
                bad.append((num, status))
                print(f"[{status}] Case{num}")
                if tail:
                    print("    " + tail.replace("\n", "\n    ")[:600])
    print(f"\n合计 {len(nums)}，异常 {len(bad)}")
    if bad:
        print("异常清单：" + " ".join(f"{n}:{s}" for n, s in bad))


if __name__ == "__main__":
    main()

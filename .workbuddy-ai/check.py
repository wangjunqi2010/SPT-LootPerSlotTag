# -*- coding: utf-8 -*-
"""静态校验：C# 括号配平 + jsonc 可解析 + jsonc 与内嵌模板键一致性。"""
import io, os, re, json, sys

ROOT = r"E:\CODE\MOD\LootPerSlotTag"

def strip_cs(src):
    """剥离注释 / 普通字符串 / 逐字字符串 / 字符字面量，返回剩余代码。"""
    out = []
    i, n = 0, len(src)
    while i < n:
        c = src[i]
        nxt = src[i+1] if i+1 < n else ''
        # 行注释
        if c == '/' and nxt == '/':
            j = src.find('\n', i)
            i = n if j < 0 else j
            continue
        # 块注释
        if c == '/' and nxt == '*':
            j = src.find('*/', i+2)
            i = n if j < 0 else j+2
            continue
        # 逐字字符串 @"..."
        if c == '@' and nxt == '"':
            i += 2
            while i < n:
                if src[i] == '"':
                    if i+1 < n and src[i+1] == '"':
                        i += 2
                        continue
                    i += 1
                    break
                i += 1
            continue
        # 插值逐字 $@"..." / @$"..."
        if (c == '$' and nxt == '@') or (c == '@' and nxt == '$'):
            i += 2
            if i < n and src[i] == '"':
                i += 1
                while i < n:
                    if src[i] == '"':
                        if i+1 < n and src[i+1] == '"':
                            i += 2
                            continue
                        i += 1
                        break
                    i += 1
            continue
        # 普通字符串 "..."（含 $"..."）
        if c == '"':
            i += 1
            while i < n:
                if src[i] == '\\':
                    i += 2
                    continue
                if src[i] == '"':
                    i += 1
                    break
                i += 1
            continue
        # 字符字面量 '...'
        if c == "'":
            i += 1
            while i < n:
                if src[i] == '\\':
                    i += 2
                    continue
                if src[i] == "'":
                    i += 1
                    break
                i += 1
            continue
        out.append(c)
        i += 1
    return ''.join(out)

def check_braces(path):
    src = io.open(path, encoding='utf-8-sig').read()
    code = strip_cs(src)
    pairs = {'{': '}', '(': ')', '[': ']'}
    closing = {v: k for k, v in pairs.items()}
    stack = []
    for ch in code:
        if ch in pairs:
            stack.append(ch)
        elif ch in closing:
            if not stack or stack[-1] != closing[ch]:
                return False, "多余的 %r" % ch
            stack.pop()
    if stack:
        return False, "未闭合 %r x%d" % (stack[-1], len(stack))
    return True, "OK"

print("=== C# 括号配平 ===")
ok_all = True
for fn in sorted(os.listdir(os.path.join(ROOT, "src"))):
    if not fn.endswith(".cs"):
        continue
    p = os.path.join(ROOT, "src", fn)
    ok, msg = check_braces(p)
    ok_all &= ok
    print("  %-24s %s" % (fn, msg))

# ---- jsonc 解析 ----
def strip_jsonc(s):
    # 去掉 // 行注释（不在字符串里）
    out = []
    i, n = 0, len(s)
    in_str = False
    while i < n:
        c = s[i]
        if in_str:
            out.append(c)
            if c == '\\':
                if i+1 < n:
                    out.append(s[i+1]); i += 2; continue
            elif c == '"':
                in_str = False
            i += 1
            continue
        if c == '"':
            in_str = True; out.append(c); i += 1; continue
        if c == '/' and i+1 < n and s[i+1] == '/':
            j = s.find('\n', i)
            i = n if j < 0 else j
            continue
        if c == '/' and i+1 < n and s[i+1] == '*':
            j = s.find('*/', i+2)
            i = n if j < 0 else j+2
            continue
        out.append(c); i += 1
    return ''.join(out)

def load_jsonc(path):
    s = io.open(path, encoding='utf-8-sig').read()
    return json.loads(strip_jsonc(s))

print("\n=== jsonc 解析 ===")
try:
    cfg = load_jsonc(os.path.join(ROOT, "LootPerSlotTag.jsonc"))
    print("  LootPerSlotTag.jsonc  解析成功，顶层键 %d 个" % len(cfg))
    print("  顶层键: %s" % ", ".join(sorted(cfg.keys())))
except Exception as e:
    ok_all = False
    print("  !! 解析失败: %s" % e)

# ---- 与内嵌模板比对 ----
mc = io.open(os.path.join(ROOT, "src", "ModConfig.cs"), encoding='utf-8-sig').read()
# 找 DefaultJsonc = @"  开始，按 C# 逐字字符串规则找结束（" 不算结束，"" 才是转义）
anchor = mc.find('DefaultJsonc = @"')
if anchor < 0:
    print("\n  !! 未能在 ModConfig.cs 里定位 DefaultJsonc 模板")
    ok_all = False
else:
    start = mc.find('@"', anchor) + 2
    j = start
    while j < len(mc):
        if mc[j] == '"':
            if j+1 < len(mc) and mc[j+1] == '"':
                j += 2
                continue
            break
        j += 1
    tmpl = mc[start:j].replace('""', '"')
    try:
        tcfg = json.loads(strip_jsonc(tmpl))
        print("\n=== 内嵌模板 vs 外部 jsonc 深度比对 ===")
        print("  顶层键 外部=%d 内嵌=%d" % (len(cfg), len(tcfg)))
        a = set(cfg.keys()); b = set(tcfg.keys())
        print("  仅外部有: %s" % (sorted(a-b) or "无"))
        print("  仅内嵌有: %s" % (sorted(b-a) or "无"))
        if a != b:
            ok_all = False
        if cfg != tcfg:
            ok_all = False
            print("  !! 两份 JSON 内容不完全一致，差异如下：")
            for k in sorted(a | b):
                if cfg.get(k) != tcfg.get(k):
                    print("     [%s] 外部=%r" % (k, cfg.get(k)))
                    print("     [%s] 内嵌=%r" % (k, tcfg.get(k)))
        else:
            print("  两份 JSON 内容完全一致 ✓")
        # 护甲 / 子弹块内部键
        for blk in ("armorClassColoring", "ammoPenetrationColoring"):
            aa = sorted(cfg.get(blk, {}).keys())
            bb = sorted(tcfg.get(blk, {}).keys())
            print("  %s 键 外部=%s 内嵌=%s" % (blk, aa, bb))
            if aa != bb:
                ok_all = False
    except Exception as e:
        ok_all = False
        print("  !! 内嵌模板解析失败: %s" % e)

print("\n=== 结论: %s ===" % ("全部通过" if ok_all else "存在问题"))
sys.exit(0 if ok_all else 1)

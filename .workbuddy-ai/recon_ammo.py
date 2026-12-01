# -*- coding: utf-8 -*-
"""侦察：子弹穿透力分布 + 各类护甲件数。"""
import json, io, collections

P = r"E:\GAME\EFT\SPT_Runtime\SPT_Data\database\templates\items.json"
d = json.load(io.open(P, encoding='utf-8-sig'))
print("顶层类型:", type(d).__name__, "条目数:", len(d))

# 找一发子弹看结构
ammo_sample = None
for k, v in d.items():
    if not isinstance(v, dict):
        continue
    pr = v.get("_props") or {}
    if "PenetrationPower" in pr:
        ammo_sample = (k, v)
        break

if ammo_sample:
    k, v = ammo_sample
    pr = v["_props"]
    print("\n=== 示例子弹 ===")
    print("  id      =", k)
    print("  _name   =", v.get("_name"))
    print("  _parent =", v.get("_parent"))
    print("  _type   =", v.get("_type"))
    print("  _props 里的相关键:")
    for kk in sorted(pr.keys()):
        if any(s in kk.lower() for s in ("penetr", "armor", "damage", "caliber", "stack", "speed", "frag", "name")):
            print("      %-30s = %r" % (kk, pr[kk]))

# ---- 子弹穿透力分布 ----
pen_hist = collections.Counter()
ammo_cnt = 0
ammo_parents = collections.Counter()
for k, v in d.items():
    if not isinstance(v, dict):
        continue
    pr = v.get("_props") or {}
    if "PenetrationPower" not in pr:
        continue
    # 排除弹药盒等（弹药盒也有 PenetrationPower 吗？先看）
    ammo_cnt += 1
    try:
        pen_hist[int(pr["PenetrationPower"])] += 1
    except Exception:
        pass
    ammo_parents[v.get("_parent")] += 1

print("\n=== 含 PenetrationPower 的物品数: %d ===" % ammo_cnt)
print("按 _parent 分组（前 10）:")
for p, c in ammo_parents.most_common(10):
    nm = d.get(p, {}).get("_name") if isinstance(d.get(p), dict) else None
    print("   %-28s x%-4d  name=%s" % (p, c, nm))

print("\n=== 穿透力分布（值: 件数）===")
for pen in sorted(pen_hist):
    print("   pen=%-4d x%d" % (pen, pen_hist[pen]))

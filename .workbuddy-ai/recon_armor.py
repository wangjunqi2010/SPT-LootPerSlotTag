# -*- coding: utf-8 -*-
"""侦察：护甲类物品（含头盔 / 弹挂）的 armorClass 分布，按父类归类。"""
import json, io, collections

P = r"E:\GAME\EFT\SPT_Runtime\SPT_Data\database\templates\items.json"
d = json.load(io.open(P, encoding='utf-8-sig'))

def name_of(i):
    v = d.get(i)
    if isinstance(v, dict):
        return v.get("_name")
    return None

def chain(i, limit=8):
    out = []
    cur = i
    for _ in range(limit):
        v = d.get(cur)
        if not isinstance(v, dict):
            break
        out.append("%s(%s)" % (v.get("_name"), cur[:8]))
        cur = v.get("_parent")
        if not cur:
            break
    return " <- ".join(out)

# 收集所有有 armorClass 的物品
buckets = collections.defaultdict(list)
for k, v in d.items():
    if not isinstance(v, dict):
        continue
    pr = v.get("_props") or {}
    if "armorClass" not in pr:
        continue
    try:
        cls = int(pr["armorClass"])
    except Exception:
        continue
    if cls <= 0:
        continue
    # 用「上溯到顶层名字」粗略分类
    cur = k
    top = None
    for _ in range(10):
        vv = d.get(cur)
        if not isinstance(vv, dict):
            break
        nm = vv.get("_name")
        if nm in ("Armor", "Helmet", "Headwear", "ChestRig", "TacticalVest", "Backpack", "Item"):
            top = nm
        cur = vv.get("_parent")
        if not cur:
            break
    buckets[top].append((k, name_of(k), cls))

print("=== 有 armorClass>0 的物品按顶层分类 ===")
total = 0
for t, lst in sorted(buckets.items(), key=lambda x: -len(x[1])):
    total += len(lst)
    cls_hist = collections.Counter(c for _, _, c in lst)
    print("\n[%s] 共 %d 件  等级分布: %s" % (t, len(lst), dict(sorted(cls_hist.items()))))
    for k, nm, c in sorted(lst, key=lambda x: (x[2], x[1] or ""))[:8]:
        print("      cls=%d  %-46s %s" % (c, nm, k[:12]))
    if len(lst) > 8:
        print("      ... 其余 %d 件" % (len(lst) - 8))
print("\n合计 %d 件" % total)

# 头盔 / 弹挂 专项：看 _parent 链
print("\n=== 抽查：几件典型头盔 / 弹挂 的父链 ===")
for kw in ("helmet", "armor", "rig", "vest"):
    pass
sample_ids = []
for k, v in d.items():
    if not isinstance(v, dict):
        continue
    nm = (v.get("_name") or "").lower()
    if nm.startswith("item_equipment_helmet") and "armor" not in nm:
        pr = v.get("_props") or {}
        if int(pr.get("armorClass") or 0) > 0:
            sample_ids.append(k)
    if len(sample_ids) >= 3:
        break
for s in sample_ids:
    v = d[s]
    pr = v["_props"]
    print("  %s  armorClass=%s" % (v.get("_name"), pr.get("armorClass")))
    print("     chain: %s" % chain(s))

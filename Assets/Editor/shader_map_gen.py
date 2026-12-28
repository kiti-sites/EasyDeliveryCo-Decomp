import pathlib, re, json
root = pathlib.Path(r"C:\Users\rafae\Downloads\EasyDeliveryRecovery\EasyDeliveryCo_Recovered")
cache = root/"Library"/"PackageCache"
shader_dir = root/"Assets"/"Shader"

# stub declared names still present
stub_names = {}
for f in shader_dir.glob("*.shader"):
    try: head = f.read_text(encoding="utf-8", errors="ignore")[:3000]
    except: continue
    m = re.search(r'Shader "([^"]+)"', head)
    if m and "DummyShaderTextExporter" in head:
        stub_names[m.group(1)] = f.name
print("stub shaders present:", len(stub_names))

# package shader declared name -> Packages/... path
pkg = {}
for f in cache.rglob("*.shader"):
    try: head = f.read_text(encoding="utf-8", errors="ignore")[:3000]
    except: continue
    m = re.search(r'Shader "([^"]+)"', head)
    if not m: continue
    name = m.group(1)
    if name not in stub_names: continue
    rel = f.relative_to(cache).as_posix()  # e.g. com.unity.render-pipelines.universal@hash/Shaders/...
    pkgname = rel.split("@")[0]
    rest = rel.split("/", 1)[1] if "/" in rel else rel
    pkgpath = f"Packages/{pkgname}/{rest}"
    pkg[name] = pkgpath

out = {n: pkg[n] for n in stub_names if n in pkg}
print("matched:", len(out))
for k, v in sorted(out.items()): print(k, "->", v)
pathlib.Path(root/"Assets"/"Editor"/"shader_map.json").write_text(json.dumps(out, indent=1), encoding="utf-8")
print("unmatched stubs:", [n for n in stub_names if n not in pkg])

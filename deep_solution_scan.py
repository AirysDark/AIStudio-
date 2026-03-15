import os
import re
import json
from collections import defaultdict

ROOT = os.getcwd()

IGNORE = [
    "_backup_before_cleanup",
    "bin",
    "obj",
    ".git"
]

print("\nAIStudio Deep Codebase Scanner\n")

namespace_pattern = re.compile(r'namespace\s+([A-Za-z0-9_.]+)')
class_pattern = re.compile(r'class\s+([A-Za-z0-9_]+)')
interface_pattern = re.compile(r'interface\s+([A-Za-z0-9_]+)')
method_pattern = re.compile(r'(public|private|protected|internal)\s+[A-Za-z0-9_<>,\[\]]+\s+([A-Za-z0-9_]+)\s*\(')
field_pattern = re.compile(r'(public|private|protected|internal)\s+[A-Za-z0-9_<>,\[\]]+\s+([A-Za-z0-9_]+)\s*;')
using_pattern = re.compile(r'using\s+([A-Za-z0-9_.]+);')
inherit_pattern = re.compile(r'class\s+[A-Za-z0-9_]+\s*:\s*([A-Za-z0-9_,\s]+)')

files = []
structure = defaultdict(list)

# -----------------------------------
# Discover files
# -----------------------------------

for root, dirs, fs in os.walk(ROOT):

    if any(x in root for x in IGNORE):
        continue

    for f in fs:
        if f.endswith(".cs"):
            path = os.path.join(root, f)
            files.append(path)

print("C# files found:", len(files))

analysis = {}
namespace_deps = defaultdict(set)
inheritance = defaultdict(list)

# -----------------------------------
# Parse files
# -----------------------------------

for f in files:

    try:
        text = open(f, encoding="utf8", errors="ignore").read()
    except:
        continue

    namespace = None

    ns = namespace_pattern.search(text)
    if ns:
        namespace = ns.group(1)

    classes = class_pattern.findall(text)
    interfaces = interface_pattern.findall(text)
    methods = method_pattern.findall(text)
    fields = field_pattern.findall(text)
    usings = using_pattern.findall(text)
    inherits = inherit_pattern.findall(text)

    method_names = [m[1] for m in methods]
    field_names = [f[1] for f in fields]

    analysis[f] = {
        "namespace": namespace,
        "classes": classes,
        "interfaces": interfaces,
        "methods": method_names,
        "fields": field_names,
        "usings": usings,
        "inherits": inherits
    }

    if namespace:
        for u in usings:
            namespace_deps[namespace].add(u)

    if inherits:
        inheritance[f].extend(inherits)

# -----------------------------------
# Project structure
# -----------------------------------

projects = defaultdict(list)

for f in analysis:

    parts = f.replace(ROOT, "").split(os.sep)

    if len(parts) > 1:
        project = parts[1]
    else:
        project = "Root"

    projects[project].append(f)

# -----------------------------------
# Create output folder
# -----------------------------------

out = os.path.join(ROOT, "scan_report")

if not os.path.exists(out):
    os.makedirs(out)

# -----------------------------------
# Save JSON
# -----------------------------------

with open(os.path.join(out, "full_analysis.json"), "w") as f:
    json.dump(analysis, f, indent=4)

# -----------------------------------
# Save readable dump
# -----------------------------------

with open(os.path.join(out, "analysis.txt"), "w") as f:

    for path,data in analysis.items():

        f.write("\nFILE: " + path + "\n")
        f.write("Namespace: " + str(data["namespace"]) + "\n")

        if data["classes"]:
            f.write("Classes:\n")
            for c in data["classes"]:
                f.write("  " + c + "\n")

        if data["interfaces"]:
            f.write("Interfaces:\n")
            for i in data["interfaces"]:
                f.write("  " + i + "\n")

        if data["methods"]:
            f.write("Methods:\n")
            for m in data["methods"]:
                f.write("  " + m + "\n")

        if data["fields"]:
            f.write("Fields:\n")
            for fl in data["fields"]:
                f.write("  " + fl + "\n")

        if data["usings"]:
            f.write("Usings:\n")
            for u in data["usings"]:
                f.write("  " + u + "\n")

# -----------------------------------
# Namespace dependency graph
# -----------------------------------

with open(os.path.join(out, "namespace_dependencies.txt"), "w") as f:

    for ns,deps in namespace_deps.items():

        f.write("\n" + ns + "\n")

        for d in deps:
            f.write("   -> " + d + "\n")

# -----------------------------------
# Inheritance
# -----------------------------------

with open(os.path.join(out, "inheritance.txt"), "w") as f:

    for file,parents in inheritance.items():

        f.write(file + "\n")

        for p in parents:
            f.write("   inherits: " + p + "\n")

# -----------------------------------
# Project structure
# -----------------------------------

with open(os.path.join(out, "project_structure.txt"), "w") as f:

    for proj,files in projects.items():

        f.write("\nPROJECT: " + proj + "\n")

        for file in files:
            f.write("   " + file + "\n")

print("\nDeep scan complete.\n")

print("Output folder:")
print("scan_report/")

print("\nFiles generated:")
print("full_analysis.json")
print("analysis.txt")
print("namespace_dependencies.txt")
print("inheritance.txt")
print("project_structure.txt")
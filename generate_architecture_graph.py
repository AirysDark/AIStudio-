import json
import os
from collections import defaultdict

print("\nAIStudio Architecture Graph Generator\n")

analysis_file = os.path.join("scan_report","full_analysis.json")

if not os.path.exists(analysis_file):
    print("scan_report/full_analysis.json not found")
    exit()

with open(analysis_file, encoding="utf8") as f:
    data = json.load(f)

namespace_deps = defaultdict(set)

for file,info in data.items():

    ns = info.get("namespace")

    if not ns:
        continue

    for u in info.get("usings",[]):
        namespace_deps[ns].add(u)

edges = []

for ns,deps in namespace_deps.items():

    for dep in deps:
        edges.append((ns,dep))

output_dir = "scan_report/architecture"

os.makedirs(output_dir, exist_ok=True)

dot_file = os.path.join(output_dir,"architecture.dot")

with open(dot_file,"w") as f:

    f.write("digraph AIStudio {\n")
    f.write("rankdir=LR;\n")
    f.write("node [shape=box];\n\n")

    for a,b in edges:

        if a.startswith("System"):
            continue

        if b.startswith("System"):
            continue

        f.write(f"\"{a}\" -> \"{b}\";\n")

    f.write("\n}")

print("Graph file created:")
print(dot_file)

print("\nNext step:")

print("Install GraphViz and run:")
print("dot -Tpng scan_report/architecture/architecture.dot -o architecture.png")
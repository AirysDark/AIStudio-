import json
import os
from collections import defaultdict

ROOT = os.getcwd()

print("\nAIStudio Code Health Analyzer\n")

# Correct location of analysis file
analysis_file = os.path.join("scan_report", "full_analysis.json")

if not os.path.exists(analysis_file):
    print("Error: scan_report/full_analysis.json not found")
    exit()

with open(analysis_file, encoding="utf8") as f:
    data = json.load(f)

classes = {}
namespaces = {}
usings = defaultdict(list)

# --------------------------------
# Collect information
# --------------------------------

for file, info in data.items():

    ns = info.get("namespace")

    namespaces[file] = ns

    for c in info.get("classes", []):
        classes[c] = file

    for u in info.get("usings", []):
        usings[file].append(u)

# --------------------------------
# Dead file detection
# --------------------------------

dead_files = []

for file in data:

    ns = namespaces.get(file)

    if not ns:
        continue

    used = False

    for other in data.values():

        if ns in other.get("usings", []):
            used = True
            break

    if not used:
        dead_files.append(file)

# --------------------------------
# Unused class detection
# --------------------------------

unused_classes = []

for class_name, file in classes.items():

    used = False

    for other in data.values():

        text = " ".join(other.get("usings", []))

        if class_name in text:
            used = True
            break

    if not used:
        unused_classes.append(class_name)

# --------------------------------
# Circular namespace detection
# --------------------------------

namespace_graph = defaultdict(set)

for file, info in data.items():

    ns = info.get("namespace")

    if not ns:
        continue

    for u in info.get("usings", []):
        namespace_graph[ns].add(u)

cycles = []

for a, deps in namespace_graph.items():

    for b in deps:

        if b in namespace_graph:

            if a in namespace_graph[b]:
                cycles.append((a, b))

# --------------------------------
# Files with no classes
# --------------------------------

no_class_files = []

for file, info in data.items():

    if not info.get("classes"):
        no_class_files.append(file)

# --------------------------------
# Large file detection
# --------------------------------

large_files = []

for file, info in data.items():

    method_count = len(info.get("methods", []))

    if method_count > 30:
        large_files.append((file, method_count))

# --------------------------------
# Output
# --------------------------------

report_dir = os.path.join("scan_report", "health_report")

os.makedirs(report_dir, exist_ok=True)

with open(os.path.join(report_dir, "dead_files.txt"), "w") as f:
    for d in dead_files:
        f.write(d + "\n")

with open(os.path.join(report_dir, "unused_classes.txt"), "w") as f:
    for c in unused_classes:
        f.write(c + "\n")

with open(os.path.join(report_dir, "namespace_cycles.txt"), "w") as f:
    for a, b in cycles:
        f.write(f"{a} <-> {b}\n")

with open(os.path.join(report_dir, "no_class_files.txt"), "w") as f:
    for n in no_class_files:
        f.write(n + "\n")

with open(os.path.join(report_dir, "large_files.txt"), "w") as f:
    for file, count in large_files:
        f.write(f"{file} : {count} methods\n")

print("Health report generated\n")

print("Output directory:")
print("scan_report/health_report/\n")

print("Files created:")
print("dead_files.txt")
print("unused_classes.txt")
print("namespace_cycles.txt")
print("no_class_files.txt")
print("large_files.txt")
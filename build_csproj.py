import os

PROJECTS = [
    "Core",
    "Workspace",
    "Models",
    "Panels",
    "UI",
    "AIEngine"
]

csproj_template = """<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

</Project>
"""

root = os.getcwd()

print("\nGenerating csproj files...\n")

for project in PROJECTS:

    folder = os.path.join(root, project)

    if not os.path.exists(folder):
        print(f"⚠ Folder missing: {project}")
        continue

    csproj_path = os.path.join(folder, f"{project}.csproj")

    with open(csproj_path, "w") as f:
        f.write(csproj_template)

    print("Created:", csproj_path)

print("\nDone.")
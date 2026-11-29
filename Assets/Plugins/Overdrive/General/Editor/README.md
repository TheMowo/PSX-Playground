# Overdrive Setup

Installer for the Overdrive Toolset Manager. Includes dependency packages for simple installation.

## How to Use

Requires Unity 6.0 or newer.

1. Import the setup `.unitypackage` into your project.
2. Setup starts automatically upon import and installs the bundled Shared Framework and Toolset Manager.
3. Once done, a dialog will confirm installation and offer a button to open the Toolset Manager immediately.

> **Note:** If automatic installation does not run for any reason, you can run it manually via **Tools > Overdrive > Install Toolset Manager Package**. Once installed, that menu entry is disabled automatically.

Setup installs from local tarballs; the Toolset Manager needs internet access
to load its catalog and download other products.

Already-installed packages are skipped. Use the Toolset Manager for updates.
Setup copies the bundled tarballs to `OverdrivePackageCache/` at the project root,
outside Assets. Keep that cache in the project: Unity Package Manager references it.

## Documentation

Full documentation is available at [overdrivetoolset.com](https://www.overdrivetoolset.com).

# StudyMap Android build and release notes

This branch is being prepared for Google Play. The current project targets Android only in this branch.

## Prerequisites

- .NET SDK 11.0.100 or a later .NET 11 servicing SDK.
- .NET MAUI 11 Android workload.
- Android SDK Platform 37 (Android 17), matching the installed .NET 11 workload, Android SDK Build-Tools, Platform-Tools and an emulator or physical device.
- JDK 21, as required by the .NET 11 Android workload.

Check the environment:

```powershell
dotnet --version
dotnet workload list
java -version
adb version
```

Install/repair the Android workload if needed:

```powershell
dotnet workload install maui-android
```

Use Android Studio SDK Manager to install **Android 17.0 (API 37)** and current Platform-Tools / Build-Tools.

## Restore and Debug deploy

From the folder containing `StudyMap.csproj`:

```powershell
dotnet workload restore .\StudyMap.csproj
dotnet restore .\StudyMap.csproj
dotnet build .\StudyMap.csproj -f net11.0-android -c Debug -t:Run
```

Start the Android emulator first. Verify it is connected:

```powershell
adb devices
```

## Release AAB

Do not publish using the placeholder application ID `com.companyname.studymap`. Replace it with the publisher-approved permanent unique ID first.

For a local unsigned/release validation build:

```powershell
dotnet publish .\StudyMap.csproj -f net11.0-android -c Release -p:AndroidPackageFormat=aab
```

The output is normally under:

```text
bin\Release\net11.0-android\
```

A Play-ready release must be signed with the upload key and enrolled in Play App Signing. Do not commit the keystore, passwords, signing properties or credentials. Configure signing locally or in a protected CI secret store after the owner has created the upload key.

## Current release blockers

1. Confirm permanent application ID.
2. Confirm publisher name and public support email.
3. Install and verify the .NET 11 Android workload and Android API 36 on the developer PC.
4. Run restore and Debug build; fix any compiler/runtime regressions from the MAUI 11 Shell migration.
5. Test the five tabs and pushed-page navigation on emulator and physical devices.
6. Audit merged manifest permissions, package dependencies and network traffic before making a local-only Data safety declaration.
7. Complete privacy policy and child-directed/Families policy review.
8. Configure signing and test the signed AAB in Play internal testing.

## Notes

- Debug uses APK deployment; Release is configured for AAB.
- The app currently has a placeholder application ID. It is deliberately not changed without the publisher's confirmation.
- The old custom Android bottom-navigation renderer was removed because it depended on the MAUI compatibility renderer package. Existing Shell tabs remain, but the old rounded navigation card and custom reselection behavior need visual/functional regression tests and may require a new handler customization.
- A successful Debug build is not equivalent to Play Store release approval.

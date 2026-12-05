# StudyMap — Google Play Store preparation plan

**Status:** Preparation in progress  
**Repository:** `Prasathche/StudyMap`  
**Base branch:** `main`  
**Preparation branch:** `playstore-preparation`  
**Release market:** India  
**Business model:** Free, no advertising, no in-app purchases  
**Architecture:** Local-only; no account system or backend planned  
**Intended audience:** All ages (including children)

> This is an implementation plan and source-code audit, not a declaration that the app is already compliant or ready to publish. Build, runtime, security, content and policy verification remain required.

## 1. Current repository findings

The reviewed source currently shows:

- .NET MAUI project targets .NET 8 for Android, iOS and Mac Catalyst, plus Windows on Windows.
- The current project references `Microsoft.Maui.Controls` version `$(MauiVersion)` and `Microsoft.Extensions.Logging.Debug` 11.0.0. `Directory.Build.props` currently pins `MauiVersion` to 11.0.10.
- Permanent Android application ID approved by the owner: `in.prasathchellappan.studymap`.
- App version is currently `1.0` with version code `1`.
- `Platforms/Android/AndroidManifest.xml` explicitly sets `allowBackup=false` and `fullBackupContent=false`; it does not explicitly declare INTERNET or ACCESS_NETWORK_STATE. The merged manifest from an actual Release build has not yet been inspected.
- Career catalogue is bundled in `Resources/Raw/careers.json`.
- Favorites, recent careers and saved roadmaps are persisted using MAUI Preferences.
- No account, backend, `HttpClient`, WebView, analytics, Firebase, advertising or crash-reporting implementation was found in the repository source search. The project file declares MAUI Controls and Debug logging packages; the complete transitive dependency list, merged Release manifest and runtime network behaviour remain unverified.
- A career-information disclaimer control exists. Career salary, demand, course and entrance-exam content still needs a source and accuracy review.
- No completed privacy policy, terms, support contact, Play listing assets or release-signing setup was identified in the repository.

## 2. Release decisions

- Market: India initially.
- Audience: all ages. Because children are included, assess the app against Google Play Families requirements and applicable Indian child/privacy requirements. Do not publish an adult-only declaration if the app is designed for children.
- Monetization: free; no ads; no in-app purchases.
- Data: intended local-only. Questionnaire answers are held in process memory during the assessment and are not persisted by the questionnaire service. Favourite career IDs, recently viewed career IDs (up to 10), and saved-roadmap career IDs are stored in MAUI Preferences. No analytics, crash-reporting, advertising, attribution, remote fonts, embedded browser content or other network SDKs may be introduced without re-evaluating privacy and Data safety disclosures.
- Publishing: Google Play Android App Bundle (AAB), Play App Signing.

## 3. Workstreams and required changes

### A. Toolchain and Android build

1. Upgrade from .NET 8 / MAUI 8 to a supported MAUI release. Preferred target is .NET 11 / MAUI 11, subject to completing the compatibility-renderer migration and validating the installed stable workloads.
2. Remove the obsolete `Microsoft.Maui.Controls.Compatibility` package reference and migrate `StudyMapShellRenderer` / `StudyMapBottomNavAppearanceTracker` to supported MAUI handlers or Shell customization. Preserve the current five-tab appearance and reselection behaviour with regression tests.
3. Resolve the MAUI package version centrally or use the MAUI workload's supported version property. Do not leave package versions blank.
4. Target Android API 36 or higher for new Play submissions as of 31 August 2026. Keep the minimum supported Android API separately configured; .NET 11 requires API 24 or higher.
5. Configure Release builds for AAB output, trimming/linking as appropriate, and test the optimized Release artifact. Do not enable NativeAOT experimentally for the first release.
6. Add reproducible build instructions and verify restore, Debug build, emulator deployment, Release publish and AAB inspection on the developer workstation.

### B. Identity, signing and release version

1. Application ID approved and set to `in.prasathchellappan.studymap`. Do not change it after first publication.
2. Confirm the public developer/organisation name and support contact.
3. Set a release display version such as `1.0.0`; keep Android version code as a positive integer and increment it for every upload.
4. Create a protected upload keystore locally. Never commit the keystore, passwords, signing properties or service credentials. Use environment variables or an ignored local properties file.
5. Enrol in Play App Signing and retain a secure backup of the upload key.

### C. Privacy and child safety

1. Inventory every permission, API, NuGet package, Android library and data flow. Confirm there is no transmission of questionnaire answers, preference values, device identifiers or diagnostics.
2. Remove INTERNET and ACCESS_NETWORK_STATE only if dependency and runtime audits confirm they are unnecessary.
3. Decide whether local preferences should be included in Android cloud/device backup. Configure backup rules consistently with the privacy policy and provide a clear in-app clear-data action.
4. Add an in-app Privacy Policy screen/link, About, support contact and clear-local-data action.
5. Publish a publicly accessible, non-geofenced HTTPS privacy-policy URL. Include developer identity, contact, local data categories, purposes, retention, deletion and third-party disclosures. Complete the policy only after the developer identity/contact details are supplied.
6. Complete Play Console Data safety and content-rating forms based on the final artifact and all included SDKs. Even apps that collect no data must complete Data safety and provide a privacy policy.
7. Review Google Play Families requirements because the chosen audience includes children. Keep the app ad-free; check child-appropriate content, app functionality, disclosures and policy requirements. Have the publisher verify applicable Indian legal obligations.

### D. Product, content and quality

1. Add provenance, last-reviewed date and source URLs for salary ranges, future demand, eligibility, exams, courses and college claims. Mark estimates and rule-derived insights as estimates.
2. Review the career questionnaire and recommendation wording so results are exploratory guidance, not psychometric diagnosis or guaranteed outcomes.
3. Test JSON loading, malformed/missing assets, empty states, favourites, recents, saved roadmaps, navigation, state restoration and clearing data.
4. Add accessible labels, screen-reader support, text scaling, contrast checks and small/large-screen layout checks.
5. Test on emulator and physical Android devices, including the Vivo T4 Pro, with clean install, upgrade, offline use, process death and low-storage scenarios.
6. Run Release-mode smoke tests and inspect crashes, ANRs, startup, memory, app size and Android compatibility changes.

### E. Play Store listing and rollout

Prepare app title, short description, full description, icon, feature graphic, phone screenshots, contact details, privacy-policy URL, content rating, target-audience declarations and Data safety answers. Use original screenshots from the final build. Release first to internal testing, then closed testing if required by the developer account, and only then production in India.

## 4. Changes already committed on `playstore-preparation`\n\n- Pinned `MauiVersion` to `11.0.10` in `Directory.Build.props` to resolve the missing package-version property.\n- Changed the Android target to `net11.0-android36.0` and set the MAUI 11 minimum Android API to 24.\n- Removed the obsolete `Microsoft.Maui.Controls.Compatibility` package reference.\n- Removed the custom Android `ShellRenderer` registration and renderer implementation so MAUI 11 uses its native handler-based Shell architecture. The existing five-tab Shell definition and shared XAML colors remain. The prior native rounded-card styling and custom tab reselection behaviour are not yet ported and require device regression testing.\n- Configured Release builds to emit an Android App Bundle while leaving Debug builds suitable for emulator APK deployment.\n- Disabled Android automatic backup and removed the app manifest's explicit INTERNET and ACCESS_NETWORK_STATE permissions. Dependency manifest merging and runtime network use still need auditing.\n- Set the owner-approved permanent application ID to `in.prasathchellappan.studymap`; verify the built APK/AAB manifest reports this exact ID.\n\n**Validation status:** GitHub source edits are committed, but no local restore/build, emulator run, signed AAB, dependency scan, or Play Console validation has been performed in this environment.\n\n## 5. Proposed implementation sequence

| Stage | Deliverable | Exit criteria |
|---|---|---|
| 0 | Baseline audit | Current main branch preserved; branch created; known blockers recorded |
| 1 | MAUI 11 migration | Compatibility renderer replaced; restore and Android Debug build pass |
| 2 | Android release configuration | API 36+ target verified; stable package ID confirmed; versioning and AAB build work |
| 3 | Privacy and Families readiness | Data-flow inventory, policy, in-app disclosures and local-data controls reviewed |
| 4 | Product QA and content review | Functional, accessibility, content and device tests pass |
| 5 | Release candidate | Signed AAB, mapping/symbol artifacts, test evidence and Play listing assets ready |
| 6 | Play Console submission | Forms complete; testing track approved; production rollout approved |

## 5. Decisions / inputs still required from the owner

- Confirm the built package and Play Console use `in.prasathchellappan.studymap`.
- Proposed public Google Play developer name: **PCTechLab** (subject to name/trademark availability checks and Play Console acceptance).
- Support/privacy contact: **prasath.chellappan@gmail.com** (owner supplied; confirm mailbox access before release).
- Publisher type: individual developer. Complete Play Console verification with legal identity details; PCTechLab is the public developer display name, not a substitute for legal verification.
- Privacy policy page drafted at `privacy-policy/index.html` on this branch. GitHub Pages is not enabled; public URL is not yet active.
- Whether the current bottom navigation must be pixel-identical or may be migrated to a standard supported MAUI Shell tab implementation.
- Confirmation of the final supported Android minimum version after considering audience and device coverage.

## 6. Build commands (after toolchain migration)

Debug deployment:

```powershell
dotnet workload list
dotnet restore StudyMap.csproj
dotnet build StudyMap.csproj -f net11.0-android36.0 -c Debug -t:Run
```

Release AAB (after signing configuration is supplied securely):

```powershell
dotnet publish StudyMap.csproj -f net11.0-android36.0 -c Release -p:AndroidPackageFormat=aab
```

The exact TFM and workload package versions must be checked against the installed stable .NET 11 Android workload before using these commands. Do not treat a successful Debug build as release approval.

## 7. Official policy and technical references

- .NET MAUI support policy: https://dotnet.microsoft.com/en-us/platform/support/policy/maui
- .NET MAUI 11 migration notes: https://learn.microsoft.com/dotnet/maui/whats-new/dotnet-11
- Google Play target API requirements: https://support.google.com/googleplay/android-developer/answer/11926878
- Google Play Families policy: https://support.google.com/googleplay/android-developer/answer/9893335
- Google Play target audience and content: https://support.google.com/googleplay/android-developer/answer/9867159
- Google Play User Data / privacy policy: https://support.google.com/googleplay/android-developer/answer/10144311
- Google Play Data safety: https://support.google.com/googleplay/android-developer/answer/10787469

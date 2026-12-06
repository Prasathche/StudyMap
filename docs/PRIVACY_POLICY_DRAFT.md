# StudyMap — Privacy Policy drafting worksheet

**DRAFT ONLY — NOT FOR PUBLICATION**

This document is a drafting aid. It must be completed and checked against the final app binary, all included libraries/SDKs, the publisher's legal identity and applicable law before it is published or submitted to Google Play.

## App and publisher

- App name: StudyMap
- Public Google Play developer name (proposed): PCTechLab (subject to name/trademark availability checks and Play Console acceptance)
- Publisher: individual developer operating publicly as PCTechLab (legal identity details must match the verified Play Console account)
- Privacy contact email: prasath.chellappan@gmail.com (update this policy if the support contact changes)
- Effective date: [DATE]
- Public policy URL: [TO BE HOSTED ON A PUBLIC HTTPS PAGE]

## Intended audience

The product owner intends StudyMap to be available to all age groups, including children. The publisher must confirm the exact Play Console age-group selections and complete a Families policy review before release.

## Data handled on the device

The reviewed questionnaire service keeps answers in process memory while the assessment is in progress; it does not write them to persistent preferences. Three local preference services persist favourite career IDs, up to ten recently viewed career IDs, and saved-roadmap career IDs. The Android source manifest sets allowBackup=false and fullBackupContent=false. Verify these details against the built Release app and provide and test an in-app clear-data control before release.

## Data sent off the device

No account, backend, HttpClient, WebView, analytics, Firebase, advertising or crash-reporting implementation was found in the repository source search. The project declares Microsoft.Maui.Controls and Microsoft.Extensions.Logging.Debug packages. The transitive dependency list, merged Release manifest and runtime network activity have not been inspected. Do not claim that no data is transmitted until those checks are complete.

## Third parties

Repository source review found MAUI Controls and Debug logging as direct package references and no analytics/advertising SDK reference. Confirm the complete transitive dependency/SBOM and generated Android manifest from the Release build before stating which third parties are present or absent.

## Retention and deletion

Local preference keys currently persist until changed or app data is cleared: favorite_career_ids, recently_viewed_career_ids (maximum ten IDs), and saved_roadmap_career_ids. Questionnaire answers are process-memory only. Android source manifest disables backup; verify the merged Release manifest. The My Career page now includes a confirmed Clear My Data action that clears favourites, recent-career IDs and saved-roadmap IDs from local preferences. Test this action on the final Release build before publication.

## Security

[DESCRIBE RELEVANT ON-DEVICE PROTECTIONS AND ANY BACKUP / DEVICE-TRANSFER BEHAVIOUR. Do not promise encryption or security controls that have not been implemented and verified.]

## Children and parents

[DESCRIBE age-appropriate design, parent contact mechanism, applicable parental rights and how questions or deletion requests are handled. Obtain legal review for applicable jurisdictions.]

## Changes and contact

[DESCRIBE HOW POLICY CHANGES WILL BE ANNOUNCED.]

For privacy questions, contact: prasath.chellappan@gmail.com

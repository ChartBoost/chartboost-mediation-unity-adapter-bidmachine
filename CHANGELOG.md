# Changelog
All notable changes to this project will be documented in this file using the standards as defined at [Keep a Changelog](https://keepachangelog.com/en/1.0.0/). This project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0).

### Version 5.2.0 *(2026-11-19)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.4.0.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.4.0.0.1`

### Changed
- BidMachine 4.0 on Android and iOS. `SetTargetingParams` and `SetPublisherInfo` now pass BidMachine first-party data through the adapters.
- `VerboseLogging` maps to the adapters' single `logging` flag; BidMachine 4.0 has no separate bid and event logging.
- Android ignores `TargetingParams.StoreId`: BidMachine 4.0 on Android has no store ID.

### Fixed
- iOS `SetTargetingParams` applied city and zip as the country, and read the blocked categories with the blocked apps' count.

### Version 5.1.15 *(2026-09-18)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.8.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.8.0`

### Version 5.1.14 *(2026-08-26)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.8.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.7.0`

### Version 5.1.13 *(2026-05-18)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.7.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.7.0`

### Version 5.1.12 *(2026-05-11)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.7.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.6.0`

### Version 5.1.11 *(2026-03-12)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.6.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.6.0`

### Version 5.1.10 *(2026-03-12)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.5.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.6.0`

### Version 5.1.9 *(2025-12-16)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.5.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.5.0`

### Version 5.1.8 *(2025-10-21)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.5.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.4.0`

### Version 5.1.7 *(2025-09-15)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.3.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.4.0`

### Version 5.1.6 *(2025-09-15)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.3.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.3.0`

### Version 5.1.5 *(2025-06-02)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.3.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.2.0`

### Version 5.1.4 *(2025-06-02)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.2.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.2.0`

Bug Fixes:
 * Added `BuildMachineBuildPostProcessor` to fix linker flags issues with native `BidMachine` iOS SDK.

### Version 5.1.3 *(2025-02-28)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.2.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.1.0`

### Version 5.1.2 *(2025-02-18)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.1.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.1.0`

### Version 5.1.1 *(2025-02-18)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.1.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.0.0`

### Version 5.1.0 *(2024-10-10)*
This version of the BidMachine Adapter supports the following native SDK dependencies:
  * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.0.+`
  * iOS: `ChartboostMediationAdapterBidMachine: ~> 5.3.0.0`

### Version 5.0.0 *(2024-08-08)*

First version of the Chartboost Mediation Unity SDK - BidMachine Adapter.

#Added
- Support for the following `BidMachine` dependencies. Notice adapter dependencies are optimistic and any patches and hot-fixes will be automatically picked up.:
    * Android: `com.chartboost:chartboost-mediation-adapter-bidmachine:5.3.0.+`
    * iOS: `ChartboostMediationAdapterBidMachine ~> 5.2.7.0`
    
- `BidMachineAdapter.cs` with Configuration Properties for `BidMachine`.
- The following properties have been added in `BidMachineAdapter.cs`
    * `string AdapterUnityVersion`
    * `string AdapterNativeVersion`
    * `string PartnerSDKVersion`
    * `string PartnerIdentifier`
    * `string PartnerDisplayName`
    * `bool TestMode`
    * `bool VerboseLogging`
- The following methods have been added in `BidMachineAdapter.cs`
    * `void SetTargetingParams(TargetingParams targetingParams)`
    * `void SetPublisherInfo(PublisherInfo publisherInfo)`

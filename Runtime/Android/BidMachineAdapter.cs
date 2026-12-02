using System;
using Chartboost.Constants;
using Chartboost.Logging;
using Chartboost.Mediation.BidMachine.Common;
using UnityEngine;

namespace Chartboost.Mediation.BidMachine.Android
{
    internal sealed partial class BidMachineAdapter : IBidMachineAdapter
    {
        [RuntimeInitializeOnLoadMethod]
        private static void RegisterInstance()
        {
            if (Application.isEditor)
                return;
            BidMachine.BidMachineAdapter.Instance = new BidMachineAdapter();
        }
        
        /// <inheritdoc/>
        public string AdapterNativeVersion
        {
            get
            {
                using var adapterConfiguration = new AndroidJavaObject(BidMachineAdapterConfiguration);
                return adapterConfiguration.Call<string>(SharedAndroidConstants.FunctionGetAdapterVersion);
            }
        }
        
        /// <inheritdoc/>
        public string PartnerSDKVersion 
        {
            get
            {
                using var adapterConfiguration = new AndroidJavaObject(BidMachineAdapterConfiguration);
                return adapterConfiguration.Call<string>(SharedAndroidConstants.FunctionGetPartnerSdkVersion);
            }
        }
        
        /// <inheritdoc/>
        public string PartnerIdentifier
        {
            get
            {
                using var adapterConfiguration = new AndroidJavaObject(BidMachineAdapterConfiguration);
                return adapterConfiguration.Call<string>(SharedAndroidConstants.FunctionGetPartnerId);
            }
        }
        
        /// <inheritdoc/>
        public string PartnerDisplayName 
        {
            get
            {
                using var adapterConfiguration = new AndroidJavaObject(BidMachineAdapterConfiguration);
                return adapterConfiguration.Call<string>(SharedAndroidConstants.FunctionGetPartnerDisplayName);
            }
        }

        /// <inheritdoc/>
        public bool TestMode
        {
            get
            {
                using var adapterConfiguration = new AndroidJavaObject(BidMachineAdapterConfiguration);
                return adapterConfiguration.Call<bool>(FunctionGetTestModeEnabled);
            }
            set
            {
                using var adapterConfiguration = new AndroidJavaObject(BidMachineAdapterConfiguration);
                adapterConfiguration.Call(FunctionSetTestModeEnabled, value);
            }
        }

        /// <inheritdoc/>
        public bool VerboseLogging
        {
            get
            {
                using var adapterConfiguration = new AndroidJavaObject(BidMachineAdapterConfiguration);
                return adapterConfiguration.Call<bool>(FunctionGetIsLoggingEnabled);
            }
            set
            {
                using var adapterConfiguration = new AndroidJavaObject(BidMachineAdapterConfiguration);
                adapterConfiguration.Call(FunctionSetLoggingEnabled, value);
            }
        }
        
        // BidMachine 4.0 takes targeting and publisher info as one FirstPartyData; Unity sets the two halves separately.
        private static readonly object FirstPartyDataLock = new();
        private static TargetingParams? _targetingParams;
        private static PublisherInfo? _publisherInfo;

        /// <inheritdoc/>
        public void SetTargetingParams(TargetingParams targetingParams)
        {
            lock (FirstPartyDataLock)
            {
                _targetingParams = targetingParams;
                ApplyFirstPartyData();
            }
        }

        /// <inheritdoc/>
        public void SetPublisherInfo(PublisherInfo publisherInfo)
        {
            lock (FirstPartyDataLock)
            {
                _publisherInfo = publisherInfo;
                ApplyFirstPartyData();
            }
        }

        private static void ApplyFirstPartyData()
        {
            try
            {
                BuildAndSetFirstPartyData();
            }
            catch (Exception e)
            {
                LogController.LogException(e);
            }
        }

        private static void BuildAndSetFirstPartyData()
        {
            using var builder = new AndroidJavaObject(BidMachineFirstPartyDataBuilder);

            if (_targetingParams is { } targeting)
            {
                SetString(builder, FunctionSetUserId, targeting.UserId);

                if (targeting.Gender.HasValue)
                {
                    using var nativeGender = ToNativeGender(targeting.Gender.Value);
                    Set(builder, FunctionSetGender, nativeGender);
                }

                if (targeting.YearOfBirth.HasValue)
                {
                    using var nativeYearOfBirth = ((int)targeting.YearOfBirth.Value).GetNativeInt();
                    Set(builder, FunctionSetYearOfBirth, nativeYearOfBirth);
                }

                if (targeting.Location.HasValue)
                {
                    using var nativeLocation = ToNativeLocation(targeting.Location.Value);
                    Set(builder, FunctionSetLocation, nativeLocation);
                }

                SetString(builder, FunctionSetCountry, targeting.Country);
                SetString(builder, FunctionSetCity, targeting.City);
                SetString(builder, FunctionSetZip, targeting.Zip);
                SetList(builder, FunctionSetKeywords, targeting.Keywords);
                SetList(builder, FunctionSetBlockedApps, targeting.BlockedApps);
                SetList(builder, FunctionSetBlockedCategories, targeting.BlockedCategories);
                SetList(builder, FunctionSetBlockedAdvertisers, targeting.BlockedAdvertisers);
                SetString(builder, FunctionSetStoreUrl, targeting.StoreUrl);
                SetString(builder, FunctionSetStoreCategory, targeting.StoreCategory);
                SetList(builder, FunctionSetStoreSubCategories, targeting.StoreSubCategories);

                if (targeting.Paid.HasValue)
                {
                    using var nativePaid = targeting.Paid.Value.GetNativeBool();
                    Set(builder, FunctionSetPaid, nativePaid);
                }

                if (ValidateArray(targeting.ExternalUserIds))
                {
                    using var nativeExternalIds = ToExternalIdsNativeList(targeting.ExternalUserIds);
                    Set(builder, FunctionSetExternalUserIds, nativeExternalIds);
                }
            }

            if (_publisherInfo is { } publisher)
            {
                SetString(builder, FunctionSetPublisherId, publisher.Id);
                SetString(builder, FunctionSetPublisherName, publisher.Name);
                SetString(builder, FunctionSetPublisherDomain, publisher.Domain);
                SetList(builder, FunctionSetPublisherCategories, publisher.Categories);
            }

            using var firstPartyData = builder.Call<AndroidJavaObject>(FunctionBuild);
            using var adapterConfiguration = new AndroidJavaObject(BidMachineAdapterConfiguration);
            adapterConfiguration.Call(FunctionSetFirstPartyData, firstPartyData);
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using Chartboost.Constants;
using Chartboost.Logging;
using Chartboost.Mediation.BidMachine.Common;
using UnityEngine;

namespace Chartboost.Mediation.BidMachine.Android
{
    internal sealed partial class BidMachineAdapter
    {
        private const string BidMachineAdapterConfiguration = "com.chartboost.mediation.bidmachineadapter.BidMachineAdapterConfiguration";

        private const string FunctionGetTestModeEnabled = "getTestModeEnabled";
        private const string FunctionSetTestModeEnabled = "setTestModeEnabled";
        private const string FunctionGetIsLoggingEnabled = "isLoggingEnabled";
        private const string FunctionSetLoggingEnabled = "setLoggingEnabled";
        private const string FunctionSetFirstPartyData = "setFirstPartyData";

        private const string BidMachineFirstPartyDataBuilder = "io.bidmachine.model.FirstPartyData$Builder";
        private const string FunctionSetUserId = "setUserId";
        private const string FunctionSetGender = "setGender";
        private const string FunctionSetYearOfBirth = "setYearOfBirth";
        private const string FunctionSetKeywords = "setKeywords";
        private const string FunctionSetCountry = "setCountry";
        private const string FunctionSetCity = "setCity";
        private const string FunctionSetZip = "setZip";
        private const string FunctionSetLocation = "setLocation";
        private const string FunctionSetExternalUserIds = "setExternalUserIds";
        private const string FunctionSetStoreUrl = "setStoreUrl";
        private const string FunctionSetPaid = "setPaid";
        private const string FunctionSetStoreCategory = "setStoreCategory";
        private const string FunctionSetStoreSubCategories = "setStoreSubCategories";
        private const string FunctionSetPublisherId = "setPublisherId";
        private const string FunctionSetPublisherName = "setPublisherName";
        private const string FunctionSetPublisherDomain = "setPublisherDomain";
        private const string FunctionSetPublisherCategories = "setPublisherCategories";
        private const string FunctionSetBlockedCategories = "setBlockedCategories";
        private const string FunctionSetBlockedAdvertisers = "setBlockedAdvertisers";
        private const string FunctionSetBlockedApps = "setBlockedApps";
        private const string FunctionBuild = "build";

        private const string BidMachineGender = "io.bidmachine.model.Gender";
        private const string BidMachineGenderFemale = "Female";
        private const string BidMachineGenderMale = "Male";
        private const string BidMachineGenderOmitted = "Omitted";

        private const string BidMachineExternalUserId = "io.bidmachine.model.ExternalUserId";

        private const string AndroidLocation = "android.location.Location";
        private const string FunctionSetLatitude = "setLatitude";
        private const string FunctionSetLongitude = "setLongitude";

        // Calls a FirstPartyData.Builder setter; it returns the builder, whose extra reference is released here.
        private static void Set(AndroidJavaObject builder, string function, object value)
        {
            using var _ = builder.Call<AndroidJavaObject>(function, value);
        }

        private static void SetString(AndroidJavaObject builder, string function, string value)
        {
            if (ValidateString(value))
                Set(builder, function, value);
        }

        private static void SetList(AndroidJavaObject builder, string function, IReadOnlyCollection<string> values)
        {
            var valid = values?.Where(ValidateString).ToList();
            if (!ValidateArray(valid))
                return;
            using var nativeList = valid.EnumerableToNativeList();
            Set(builder, function, nativeList);
        }

        private static AndroidJavaObject ToNativeGender(Gender gender)
        {
            using var genderClass = new AndroidJavaClass(BidMachineGender);
            var name = gender switch
            {
                Gender.FEMALE => BidMachineGenderFemale,
                Gender.MALE => BidMachineGenderMale,
                _ => BidMachineGenderOmitted
            };
            return genderClass.GetStatic<AndroidJavaObject>(name);
        }

        private static AndroidJavaObject ToNativeLocation(Location location)
        {
            var nativeLocation = new AndroidJavaObject(AndroidLocation, string.Empty);
            nativeLocation.Call(FunctionSetLatitude, location.Latitude);
            nativeLocation.Call(FunctionSetLongitude, location.Longitude);
            return nativeLocation;
        }

        private static AndroidJavaObject ToExternalIdsNativeList(IReadOnlyDictionary<string, string> source)
        {
            var nativeList = new AndroidJavaObject(SharedAndroidConstants.ClassArrayList);
            foreach (var externalUserId in source)
            {
                if (!ValidateString(externalUserId.Key) || !ValidateString(externalUserId.Value))
                {
                    LogController.Log($"Failed to add external id: {externalUserId.Key}/{externalUserId.Value}", LogLevel.Warning);
                    continue;
                }

                using var nativeExternalUserId = new AndroidJavaObject(BidMachineExternalUserId, externalUserId.Key, externalUserId.Value);
                nativeList.Call<bool>(SharedAndroidConstants.FunctionAdd, nativeExternalUserId);
            }
            return nativeList;
        }

        private static bool ValidateString(string value) => !string.IsNullOrWhiteSpace(value);

        private static bool ValidateArray<T>(IReadOnlyCollection<T> value) => value != null && value.Count != 0;
    }
}

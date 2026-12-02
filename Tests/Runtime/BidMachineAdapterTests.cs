using System.Collections.Generic;
using Chartboost.Mediation.BidMachine;
using Chartboost.Mediation.BidMachine.Common;
using Chartboost.Testing;
using NUnit.Framework;

namespace Chartboost.Tests
{
    internal class BidMachineAdapterTests
    {
        [Test]
        public void Identity() => AdapterContract.AssertIdentity("bidmachine", "BidMachine", BidMachineAdapter.AdapterUnityVersion,
            BidMachineAdapter.PartnerIdentifier, BidMachineAdapter.PartnerDisplayName, BidMachineAdapter.AdapterNativeVersion, BidMachineAdapter.PartnerSDKVersion);

        [Test]
        public void TestModeKeepsItsValue()
            => AdapterContract.AssertKeeps(() => BidMachineAdapter.TestMode, value => BidMachineAdapter.TestMode = value, true, false);

        [Test]
        public void VerboseLoggingKeepsItsValue()
            => AdapterContract.AssertKeeps(() => BidMachineAdapter.VerboseLogging, value => BidMachineAdapter.VerboseLogging = value, true, false);

        // BidMachineDefault's setters are silent no-ops, so these only have to not throw.
        [Test]
        public void SetTargetingParamsDoesNotThrow()
        {
            var targetingParams = new TargetingParams
            {
                UserId = "TEST_USER_ID",
                Gender = Gender.MALE,
                YearOfBirth = 1990,
                Location = new Location(30.2672, 97.7431),
                Country = "United States",
                City = "Austin",
                Zip = "73301",
                Keywords = new[] { "whale", "mobile", "gaming" },
                BlockedApps = new[] { "com.test.id", "com.test.id2" },
                BlockedCategories = new[] { "IAB2", "IAB2-3" },
                BlockedAdvertisers = new[] { "tes.id.2", "test.id.1" },
                StoreUrl = "https://play.google.com/store/apps/details?id=com.android.chrome",
                StoreId = "com.android.chrome",
                StoreCategory = "Utilities",
                StoreSubCategories = new[] { "Internet", "Browser" },
                Paid = false,
                ExternalUserIds = new Dictionary<string, string> { { "Meta", "META_USER_ID" }, { "PLAYFAB", "PLAYFAB_USER_ID" } }
            };

            Assert.DoesNotThrow(() => BidMachineAdapter.SetTargetingParams(targetingParams));
        }

        [Test]
        public void SetPublisherInfoDoesNotThrow()
        {
            var publisherInfo = new PublisherInfo("chartboost", "Chartboost", "chartboost.com", new[] { "ads", "games", "mobile" });

            Assert.DoesNotThrow(() => BidMachineAdapter.SetPublisherInfo(publisherInfo));
        }
    }
}

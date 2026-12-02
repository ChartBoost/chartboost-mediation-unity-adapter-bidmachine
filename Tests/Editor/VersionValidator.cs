using Chartboost.Editor;
using Chartboost.Mediation.BidMachine;
using NUnit.Framework;

namespace Chartboost.Mediation.BidMachine.Tests.Editor
{
    internal class VersionValidator
    {
        private const string UnityPackageManagerPackageName = "com.chartboost.mediation.unity.adapter.bidMachine";
        private const string NuGetPackageName = "Chartboost.CSharp.Mediation.Unity.Adapter.BidMachine";
        
        [Test]
        public void ValidateVersion() 
            => VersionCheck.ValidateVersions(UnityPackageManagerPackageName, NuGetPackageName, BidMachineAdapter.AdapterUnityVersion);
    }
}

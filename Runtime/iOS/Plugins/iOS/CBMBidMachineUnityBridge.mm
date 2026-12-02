#import "CBMDelegates.h"
#import "ChartboostUnityUtilities.h"
#import "CoreLocation/CoreLocation.h"
#import <BidMachine/BidMachine-Swift.h>
#import <ChartboostMediationAdapterBidMachine/ChartboostMediationAdapterBidMachine-Swift.h>

// BidMachine 4.0 takes targeting and publisher info as one first-party data provider per instance; the
// adapter applies `firstPartyDataProvider` to its instance. Unity sets the two halves separately.
@interface CBMBidMachineFirstPartyData : NSObject <BidMachineFirstPartyDataProvider>
@property (nonatomic, copy, nullable) NSString *userId;
@property (nonatomic) BidMachineGender gender;
@property (nonatomic, strong, nullable) NSNumber *yearOfBirth;
@property (nonatomic, copy, nullable) NSArray<NSString *> *keywords;
@property (nonatomic, copy, nullable) NSString *country;
@property (nonatomic, copy, nullable) NSString *city;
@property (nonatomic, copy, nullable) NSString *zip;
@property (nonatomic, strong, nullable) CLLocation *location;
@property (nonatomic, copy, nullable) NSArray<BidMachineExternalId *> *externalIds;
@property (nonatomic, copy, nullable) NSString *storeId;
@property (nonatomic, copy, nullable) NSURL *storeUrl;
@property (nonatomic, strong, nullable) NSNumber *paid;
@property (nonatomic, copy, nullable) NSString *storeCategory;
@property (nonatomic, copy, nullable) NSArray<NSString *> *storeSubcategories;
@property (nonatomic, copy, nullable) NSString *publisherId;
@property (nonatomic, copy, nullable) NSString *publisherName;
@property (nonatomic, copy, nullable) NSString *publisherDomain;
@property (nonatomic, copy, nullable) NSArray<NSString *> *publisherCategories;
@property (nonatomic, copy, nullable) NSArray<NSString *> *blockedCategories;
@property (nonatomic, copy, nullable) NSArray<NSString *> *blockedAdvertisers;
@property (nonatomic, copy, nullable) NSArray<NSString *> *blockedApps;
@end

@implementation CBMBidMachineFirstPartyData
@end

// BidMachine copies the provider on assignment, so each update re-assigns it.
static CBMBidMachineFirstPartyData *firstPartyData = [CBMBidMachineFirstPartyData new];

extern "C" {

    const char * _CBMBidMachineAdapterAdapterVersion(){
        return toCStringOrNull([BidMachineAdapterConfiguration adapterVersion]);
    }

    const char * _CBMBidMachineAdapterPartnerSDKVersion(){
        return toCStringOrNull([BidMachineAdapterConfiguration partnerSDKVersion]);
    }

    const char * _CBMBidMachineAdapterPartnerId(){
        return toCStringOrNull([BidMachineAdapterConfiguration partnerID]);
    }

    const char * _CBMBidMachineAdapterPartnerDisplayName(){
        return toCStringOrNull([BidMachineAdapterConfiguration partnerDisplayName]);
    }

    BOOL _CBMBidMachineAdapterGetTestMode(){
        return [BidMachineAdapterConfiguration testMode];
    }

    void _CBMBidMachineAdapterSetTestMode(BOOL testMode){
        [BidMachineAdapterConfiguration setTestMode:testMode];
    }

    BOOL _CBMBidMachineAdapterGetVerboseLogging(){
        return [BidMachineAdapterConfiguration logging];
    }

    void _CBMBidMachineAdapterSetVerboseLogging(BOOL verboseLogging){
        [BidMachineAdapterConfiguration setLogging:verboseLogging];
    }

    void _CBMBidMachineAdapterSetTargetingParams(const char * userId, int gender, int yearOfBirth,
                                                 double latitude, double longitude, const char * country, const char * city, const char * zip, const char * keywordsJson, const char ** blockedAppsArray, int blockedAppsCount, const char ** blockedCategoriesArray,
                                                 int blockedCategoriesCount, const char ** blockedAdvertisersArray, int blockedAdvertisersCount, const char * storeUrl,
                                                 const char * storeId, const char * storeCategory, const char ** storeSubCategoriesArray, int storeSubCategoriesCount, int paid,
                                                 const char * externalUserIdsJson){
        firstPartyData.userId = toNSStringOrNull(userId);
        firstPartyData.gender = (BidMachineGender)gender;
        firstPartyData.yearOfBirth = yearOfBirth != -1 ? @(yearOfBirth) : nil;
        firstPartyData.location = latitude != -1 && longitude != -1 ? [[CLLocation alloc] initWithLatitude:latitude longitude:longitude] : nil;
        firstPartyData.country = toNSStringOrNull(country);
        firstPartyData.city = toNSStringOrNull(city);
        firstPartyData.zip = toNSStringOrNull(zip);
        id keywords = toObjectFromJson(keywordsJson);
        firstPartyData.keywords = [keywords isKindOfClass:NSArray.class] ? keywords : nil;
        firstPartyData.blockedApps = toNSMutableArray(blockedAppsArray, blockedAppsCount);
        firstPartyData.blockedCategories = toNSMutableArray(blockedCategoriesArray, blockedCategoriesCount);
        firstPartyData.blockedAdvertisers = toNSMutableArray(blockedAdvertisersArray, blockedAdvertisersCount);
        NSString *nativeStoreUrl = toNSStringOrNull(storeUrl);
        firstPartyData.storeUrl = nativeStoreUrl != nil ? [NSURL URLWithString:nativeStoreUrl] : nil;
        firstPartyData.storeId = toNSStringOrNull(storeId);
        firstPartyData.storeCategory = toNSStringOrNull(storeCategory);
        firstPartyData.storeSubcategories = toNSMutableArray(storeSubCategoriesArray, storeSubCategoriesCount);
        firstPartyData.paid = paid != -1 ? @(paid != 0) : nil;
        NSMutableArray<BidMachineExternalId *> *externalIds = [NSMutableArray array];
        [toNSDictionary(externalUserIdsJson) enumerateKeysAndObjectsUsingBlock:^(NSString *source, NSString *value, BOOL *stop) {
            [externalIds addObject:[[BidMachineExternalId alloc] initWithSourceId:source value:value]];
        }];
        firstPartyData.externalIds = externalIds;
        [BidMachineAdapterConfiguration setFirstPartyDataProvider:firstPartyData];
    }

    void _CBMBidMachineAdapterSetPublisherInfo(const char* publisherId, const char* name, const char* domain, const char** categoriesArray, int categoriesCount){
        firstPartyData.publisherId = toNSStringOrNull(publisherId);
        firstPartyData.publisherName = toNSStringOrNull(name);
        firstPartyData.publisherDomain = toNSStringOrNull(domain);
        firstPartyData.publisherCategories = toNSMutableArray(categoriesArray, categoriesCount);
        [BidMachineAdapterConfiguration setFirstPartyDataProvider:firstPartyData];
    }
}

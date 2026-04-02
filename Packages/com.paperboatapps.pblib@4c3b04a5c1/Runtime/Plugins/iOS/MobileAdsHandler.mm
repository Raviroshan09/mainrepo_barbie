//
//  MobileAdsHandler.cpp
//  UnityFramework
//
//  Created by Ashish Kumar Swain on 18/04/23.
//
#import "MobileAdsHandler.h"
#ifdef KIDDOPIA
#import <GoogleMobileAds/GoogleMobileAds.h>
#import "UnityLoggerProxy.h"
#import <Firebase/Firebase.h>
#import <FirebaseAnalytics/FirebaseAnalytics.h>
//#import <Toast/Toast.h>

@interface MobileAdsHandler() <GADFullScreenContentDelegate>
/// The rewarded interstitial ad.
@property(nonatomic) GADRewardedInterstitialAd *rewardedInterstitialAd;

/// The interstitial ad.
@property(nonatomic, strong) GADInterstitialAd *interstitial;

/// A pre-loaded rewarded ad.
@property(nonatomic, strong) GADRewardedAd *rewardedAd;

@property(nonatomic) NSString* rewardedInterstitialAdUnitID,*interstitialAdUnitID,*rewardedAdUnitID;

@property(nonatomic) bool showingRewardedInterstitial;
@property(nonatomic) bool showingInterstitial;
@property(nonatomic) bool showingRewardedAd;

@end
#endif

typedef void (^_Nullable AdDimissCallback)();
MobileAdsCallbackFunction adDismissCallbackFunc = NULL;
MobileAdsCallbackFunction rewardedInterstitialNotReadyCallbackFunc = NULL;
MobileAdsCallbackFunction rewardedInterstitialSuccessCallbackFunc = NULL;
MobileAdsCallbackFunction errorDuringPresentingCallbackFunc = NULL;
AdDimissCallback adDismissCallback = NULL;
MobileAdsCallbackFunction rewardAdNotReadyCallbackFunc = NULL;
MobileAdsCallbackFunction rewardAdSuccessCallbackFunc = NULL;
NSString *gameName;
NSString *subGameName;

NSString *AD_START_EVENT = @"AdStart";
NSString *AD_DISMISSED_EVENT = @"AdDismissed";
NSString *GAME_PROP_KEY = @"Game";
NSString *SUB_GAME_PROP_KEY = @"SubGame";
NSString *TYPE_KEY = @"Type";
NSString *REWARDED_TYPE = @"Rewarded";
NSString *INTERSTITIAL_TYPE = @"Interstitial";

@implementation MobileAdsHandler

+(UIViewController*) getTopViewController {
    UIViewController* topMostVC = [[[UIApplication sharedApplication] keyWindow] rootViewController];
    while ([topMostVC presentedViewController] && !topMostVC.presentedViewController.beingDismissed) {
        topMostVC = [topMostVC presentedViewController];
    }
    return topMostVC;
}

+ (MobileAdsHandler *)sharedInstance {
    static MobileAdsHandler *sharedInstance = nil;
    static dispatch_once_t onceToken;
    dispatch_once(&onceToken, ^{
        sharedInstance = [[self alloc] init];
    });
    return sharedInstance;
}

#ifdef KIDDOPIA
- (id)init {
    if (self = [super init]) {
        if([[[[NSBundle mainBundle] appStoreReceiptURL] absoluteString] containsString:@"sandbox"]) {
            self.rewardedInterstitialAdUnitID = @"ca-app-pub-3940256099942544/6978759866";
            self.interstitialAdUnitID = @"ca-app-pub-3940256099942544/4411468910";
            self.rewardedAdUnitID = @"ca-app-pub-3940256099942544/1712485313";
        } else {
            self.rewardedInterstitialAdUnitID = @"ca-app-pub-3940256099942544/6978759866";
            self.interstitialAdUnitID = @"ca-app-pub-3278837253297141/2397811828";
            self.rewardedAdUnitID = @"ca-app-pub-3278837253297141/6608197143";
        }
        [GADMobileAds.sharedInstance startWithCompletionHandler:^(GADInitializationStatus * _Nonnull status){
            // Handle the initialization status
            if (status.adapterStatusesByClassName) {
                UNITY_LOG(@"MobileAdsHandler::Mobile ADs initialized successfully");
                self.showingInterstitial = false;
                self.showingRewardedInterstitial = false;
                
//                [self loadInterstitialAd];
//                [self loadRewardedInterstitialAd];
                [self loadRewardedAd];
                // The SDK was initialized successfully
            } else {
                // Initialization failed
                UNITY_LOG(@"MobileAdsHandler::Mobile ADs Initialization failed");
            }
        }];
        
        GADMobileAds.sharedInstance.requestConfiguration.tagForChildDirectedTreatment = @YES;
        GADMobileAds.sharedInstance.requestConfiguration.tagForUnderAgeOfConsent = @YES;
//        GADMobileAds.sharedInstance.requestConfiguration.testDeviceIdentifiers= @[@"8ed6de49e23695553d41afcf6a0d7536" , @"36e37c78eae0414caefe48c94fb63352"];
}
    return self;
}

- (void)loadRewardedInterstitialAd {
    GADRequest *request = [GADRequest request];
    [GADRewardedInterstitialAd loadWithAdUnitID:self.rewardedInterstitialAdUnitID
                                        request:request
                              completionHandler:^(GADRewardedInterstitialAd *ad, NSError *error) {
        if (error) {
            UNITY_LOG(@"Failed to load rewarded interstitial ad with error: %@",
                      error.localizedDescription);
        } else {
            UNITY_LOG(@"Rewarded interstitial ad loaded");
            self.rewardedInterstitialAd = ad;
            self.rewardedInterstitialAd.fullScreenContentDelegate = self;
        }
    }];
}

- (void)showRewardedInterstitialAd:(void(^_Nullable)() ) _AdDismissCallback : (void(^_Nullable)()) onSuccessCallback : (void(^_Nullable)()) onAdNotReadyCallback {
    adDismissCallback = _AdDismissCallback;
      if (self.rewardedInterstitialAd) {
          self.showingRewardedInterstitial = true;
          [self.rewardedInterstitialAd presentFromRootViewController:[MobileAdsHandler getTopViewController]
           userDidEarnRewardHandler:^{
              onSuccessCallback();
          }];
      } else {
          NSLog(@"Ad wasn't ready");
          [self loadRewardedInterstitialAd];
          onAdNotReadyCallback();
      }
}

- (void) loadInterstitialAd  {
  GADRequest *request = [GADRequest request];
  [GADInterstitialAd
   loadWithAdUnitID:self.interstitialAdUnitID
   request:request
   completionHandler:^(GADInterstitialAd *ad, NSError *error) {
      if (error) {
          UNITY_LOG(@"Failed to load interstitial ad with error: %@", [error localizedDescription]);
//          [[MobileAdsHandler getTopViewController].view makeToast:[@"Interstitial ad failed to load: " stringByAppendingString:error.localizedDescription]];
          [self performSelector:@selector(loadInterstitialAd) withObject:nil afterDelay:180];
          return;
      } else {
          UNITY_LOG(@"MobileAdsHandler::Rewarded ad loaded.");
//          [[MobileAdsHandler getTopViewController].view makeToast:@"Interstitial ad loaded"];
          self.interstitial = ad;
          self.interstitial.fullScreenContentDelegate = self;
          [self.interstitial setPaidEventHandler:^(GADAdValue * _Nonnull value) {
              [FIRAnalytics logEventWithName:@"ad_revenue" parameters:@{
                  kFIRParameterAdPlatform: @"AdMob",
                  kFIRParameterCurrency: value.currencyCode, // All Applovin revenue is sent in USD
                  kFIRParameterValue: value.value
              }];
          }];
      }
  }];
}

- (bool)isInterstitialAdReady{
    bool isInterstitialAdAssigned = self.interstitial;
    NSError *error;
    bool canPresent = [self.interstitial canPresentFromRootViewController:[MobileAdsHandler getTopViewController] error:&error];
    if(!canPresent)
        UNITY_LOG(@"MobileAdsHandler::isInterstitialAdReady : %@", error);
    return isInterstitialAdAssigned && canPresent;
}

- (void)showInterstitialAd:(void(^_Nullable)() ) _AdDismissCallback {
    adDismissCallback = _AdDismissCallback;
    NSError *error;
    if(self.interstitial &&
       [self.interstitial canPresentFromRootViewController:[MobileAdsHandler getTopViewController] error:&error]){
        [self.interstitial presentFromRootViewController:[MobileAdsHandler getTopViewController]];
        self.showingInterstitial = true;
        NSMutableDictionary *param = [NSMutableDictionary dictionaryWithDictionary:@{
            TYPE_KEY: INTERSTITIAL_TYPE,
            GAME_PROP_KEY : gameName
        }];
        
        if (subGameName != nil && subGameName.length > 0) {
            [param setObject:subGameName forKey:SUB_GAME_PROP_KEY];
        }
        [FIRAnalytics logEventWithName: AD_START_EVENT parameters: param];
    }else{
        UNITY_LOG(@"MobileAdsHandler::showInterstitialAd on Error%@ ", error);
        self.interstitial = nil;
        [self loadInterstitialAd];
        _AdDismissCallback();
    }
}

- (void)loadRewardedAd {
    GADRequest *request = [GADRequest request];
    [GADRewardedAd
     loadWithAdUnitID:self.rewardedAdUnitID
     request:request
     completionHandler:^(GADRewardedAd *ad, NSError *error) {
        if (error) {
            UNITY_LOG(@"MobileAdsHandler::Rewarded ad failed to load with error: %@", [error localizedDescription]);
//            [[MobileAdsHandler getTopViewController].view makeToast:[@"Rewarded ad failed to load: " stringByAppendingString:error.localizedDescription]];
            [self performSelector:@selector(loadRewardedAd) withObject:nil afterDelay:10];
        } else {
            UNITY_LOG(@"MobileAdsHandler::Rewarded ad loaded.");
//            [[MobileAdsHandler getTopViewController].view makeToast:@"Rewarded ad loaded"];
            self.rewardedAd = ad;
            self.rewardedAd.fullScreenContentDelegate = self;
            [self.rewardedAd setPaidEventHandler:^(GADAdValue * _Nonnull value) {
                [FIRAnalytics logEventWithName:@"ad_revenue" parameters:@{
                    kFIRParameterAdPlatform: @"AdMob",
                    kFIRParameterCurrency: value.currencyCode, // All Applovin revenue is sent in USD
                    kFIRParameterValue: value.value
                }];
            }];
        }
    }];
}

- (bool)isRewardAdReady{
    bool isRewardedAdAssigned = self.rewardedAd;
    NSError *error;
    bool canPresent = [self.rewardedAd canPresentFromRootViewController:[MobileAdsHandler getTopViewController] error:&error];
    if(!canPresent)
        UNITY_LOG(@"MobileAdsHandler::isRewardedAdReady : %@",error);
    return isRewardedAdAssigned && canPresent;
}

- (void)showRewardedAd:(void(^_Nullable)() ) _AdDismissCallback : (void(^_Nullable)()) onSuccessCallback : (void(^_Nullable)()) onErrorCallback {
    adDismissCallback = _AdDismissCallback;
    NSError *error;
    if (self.rewardedAd && [self.rewardedAd canPresentFromRootViewController:[MobileAdsHandler getTopViewController] error:&error]) {
        self.showingRewardedAd = true;
        NSMutableDictionary *param = [NSMutableDictionary dictionaryWithDictionary:@{
            TYPE_KEY: INTERSTITIAL_TYPE,
            GAME_PROP_KEY : gameName
        }];
        
        if (subGameName != nil && subGameName.length > 0) {
            [param setObject:subGameName forKey:SUB_GAME_PROP_KEY];
        }
        [FIRAnalytics logEventWithName: AD_START_EVENT parameters:param];
        [self.rewardedAd presentFromRootViewController:[MobileAdsHandler getTopViewController]
                              userDidEarnRewardHandler:^{
            onSuccessCallback();
        }];
    } else{
        UNITY_LOG(@"MobileAdsHandler::ShowRewardedAd On Error %@", error);
        self.rewardedAd = nil;
        [self loadRewardedAd];
        onErrorCallback();
    }
}

-(void)checkRefreshAds{
    if(self.interstitial){
        UNITY_LOG(@"MobileAdsHandle::checkRefreshAds : Interstitial Ad");
        self.interstitial = nil;
        [self loadInterstitialAd];
    }
    
    if(self.rewardedAd){
        UNITY_LOG(@"MobileAdsHandle::checkRefreshAds : Rewarded Ad");
        self.rewardedAd = nil;
        [self loadRewardedAd];
    }
}

#pragma GADFullScreeContentDelegate implementation

- (void)adWillPresentFullScreenContent:(id<GADFullScreenPresentingAd>)ad {
    UNITY_LOG(@"MobileAdsHandler::Ad did present full screen content.");
}

- (void)ad:(id)ad didFailToPresentFullScreenContentWithError:(NSError *)error {
    UNITY_LOG(@"MobileAdsHandler::Ad failed to present full screen content with error %@.", error.localizedDescription);
    self.rewardedInterstitialAd = nil;
    errorDuringPresentingCallbackFunc();
}

- (void)adDidDismissFullScreenContent:(id)ad {
    UNITY_LOG(@"MobileAdsHandler::Ad did dismiss full screen content.");
    if(adDismissCallback) {
        adDismissCallback();
        adDismissCallback = NULL;
    }
    if(self.showingInterstitial){
        self.interstitial = nil;
        self.showingInterstitial = false;
        [FIRAnalytics logEventWithName: AD_DISMISSED_EVENT parameters: @{
              TYPE_KEY: INTERSTITIAL_TYPE
            }];
        [self loadInterstitialAd];
    }else if (self.showingRewardedInterstitial){
        self.rewardedInterstitialAd = nil;
        self.showingRewardedInterstitial = false;
        [self loadRewardedInterstitialAd];
    }else if(self.showingRewardedAd){
        self.rewardedAd = nil;
        self.showingRewardedAd = false;
        [FIRAnalytics logEventWithName: AD_DISMISSED_EVENT parameters: @{
              TYPE_KEY: REWARDED_TYPE
            }];
        [self loadRewardedAd];
    }
}

-(void) applicationWillTerminate {
    NSLog(@"[MobileAdsHandler::applicationWillTerminate]");
    adDismissCallback = NULL;
    rewardAdSuccessCallbackFunc = NULL;
    rewardAdNotReadyCallbackFunc = NULL;
}

#endif

@end

extern "C" {
    void _SetAdDismissDelegate(MobileAdsCallbackFunction callback){
        adDismissCallbackFunc = callback;
    }

    void _SetErrorDuringPresentingDelegate(MobileAdsCallbackFunction callback){
        errorDuringPresentingCallbackFunc = callback;
    }

    void _InitialiseADMob(){
        [MobileAdsHandler sharedInstance];
    }
    
    void _ShowRewardedInterstitial(MobileAdsCallbackFunction _AdDismissCallback, MobileAdsCallbackFunction _OnSuccess, MobileAdsCallbackFunction _AdNotReady ){
        adDismissCallbackFunc = _AdDismissCallback;
        rewardAdSuccessCallbackFunc = _OnSuccess;
        rewardAdNotReadyCallbackFunc = _AdNotReady;
        [[MobileAdsHandler sharedInstance] showRewardedInterstitialAd:^{
            adDismissCallbackFunc();
        } :^{
            rewardedInterstitialSuccessCallbackFunc();
        } :^{
            rewardedInterstitialNotReadyCallbackFunc();
        }];
    }

    void _ShowInterstitial(MobileAdsCallbackFunction callback, const char *_GameName, const char *_SubGameName) {
        adDismissCallbackFunc = callback;
        gameName = [NSString stringWithUTF8String:_GameName];
        subGameName = [NSString stringWithUTF8String:_SubGameName];
        [[MobileAdsHandler sharedInstance] showInterstitialAd:^{
            adDismissCallbackFunc();
        }];
    }

    bool _IsInterstitialAdReady(){
        return [[MobileAdsHandler sharedInstance] isInterstitialAdReady];
    }

    bool _IsRewardedAdReady(){
        return [[MobileAdsHandler sharedInstance] isRewardAdReady];
    }

    void _ShowRewardedAd(MobileAdsCallbackFunction _AdDismissCallback, MobileAdsCallbackFunction _OnSuccess, MobileAdsCallbackFunction _AdNotReady, const char *_GameName, const char *_SubGameName) {
        adDismissCallbackFunc = _AdDismissCallback;
        rewardAdSuccessCallbackFunc = _OnSuccess;
        rewardAdNotReadyCallbackFunc = _AdNotReady;
        gameName = [NSString stringWithUTF8String:_GameName];
        subGameName = [NSString stringWithUTF8String:_SubGameName];
        [[MobileAdsHandler sharedInstance] showRewardedAd:^{
            adDismissCallbackFunc();
        } :^{
            rewardAdSuccessCallbackFunc();
        } :^{
            rewardAdNotReadyCallbackFunc();
        }];
    }

    void _RefreshAds(){
#ifdef KIDDOPIA
        [[MobileAdsHandler sharedInstance] checkRefreshAds];
#endif
    }
}

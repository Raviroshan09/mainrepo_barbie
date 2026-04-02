//
//  MobileAdsHandler.h
//  UnityFramework
//
//  Created by Ashish Kumar Swain on 19/04/23.
//

#import <Foundation/Foundation.h>

#ifdef __cplusplus
extern "C" {
#endif
typedef void (*MobileAdsCallbackFunction)();
#ifdef __cplusplus
}
#endif

__attribute__ ((visibility("default")))
@interface MobileAdsHandler : NSObject

+ (MobileAdsHandler *_Nonnull)sharedInstance;
- (bool) isInterstitialAdReady;
- (void) showInterstitialAd : (void(^_Nullable)() ) adDismissCallback;
- (void) showRewardedInterstitialAd:(void(^_Nullable)() ) adDismissCallback : (void(^_Nullable)()) onSuccessCallback : (void(^_Nullable)()) onAdNotReadyCallback;
- (bool) isRewardAdReady;
- (void) showRewardedAd:(void(^_Nullable)() ) adDismissCallback : (void(^_Nullable)()) onSuccessCallback : (void(^_Nullable)()) onErrorCallback;
-(void) applicationWillTerminate;

@end

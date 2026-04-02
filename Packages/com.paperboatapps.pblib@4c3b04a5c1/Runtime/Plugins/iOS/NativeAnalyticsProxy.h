//
//  NativeAnalyticsProxy.h
//  UnityFramework
//
//  Created by James on 05/04/21.
//

#import <Foundation/Foundation.h>
//#import

// PBAnalyticsProtocol defines protocol with methods you want to be called from managed
@protocol PBAnalyticsProtocol

@required
- (void)addDefaultEventParameter:(NSString*_Nullable)name withValue:(NSString* _Nullable)value;
- (void)trackEvent:(NSString*)event withProperties:(NSDictionary*)properties;
- (void)trackCriticalEvent:(NSString*)event withProperties:(NSDictionary*)properties;
- (void)setUserProperty:(NSString*)key withValue:(NSString*)value;
- (void)trackScreen:(NSString*) screenName;
- (void)trackContentSelection:(NSString*)contentName withContentType:(NSString*)contentType;
- (NSUInteger)getLaunchCount;
- (NSUInteger)getNumDaysSinceInstall;
- (NSUInteger)getNumSecondsSinceInstall;
- (void)setUserId:(NSString*) userId;
- (void)setUserName:(NSString*) name;
- (void)setEmail:(NSString*) email;
- (void)setPhoneNumber:(NSString*) phoneNumber;

@end

__attribute__ ((visibility("default")))
@interface NativeAnalyticsAPI : NSObject
// call it any time after UnityFrameworkLoad to set object implementing PBAnalyticsProtocol methods
+ (void) registerAPIforAnalytics:(id<PBAnalyticsProtocol>) aApi;
@end


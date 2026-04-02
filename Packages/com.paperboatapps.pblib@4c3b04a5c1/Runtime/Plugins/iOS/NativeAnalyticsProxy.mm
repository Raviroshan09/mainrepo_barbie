//
//  NativeAnalyticsProxy.m
//  UnityFramework
//
//  Created by James on 05/04/21.
//

#import "NativeAnalyticsProxy.h"
#include <map>
#import "Utility.h"
#import <StoreKit/StoreKit.h>
#import "UnityLoggerProxy.h"

extern "C" {
    const char* _storeCountry() {
        static NSString* storeCountryCode = @"";
        dispatch_async(dispatch_get_global_queue(DISPATCH_QUEUE_PRIORITY_DEFAULT, 0), ^{
            SKStorefront *storeFront = [[SKPaymentQueue defaultQueue] storefront];
            if(storeFront) {
                storeCountryCode = storeFront.countryCode;
                UNITY_LOG(@"storeCountryCode : %@",storeCountryCode);
            }
        });
        return cStringCopy(storeCountryCode.UTF8String);
    }
}

@implementation NativeAnalyticsAPI
id<PBAnalyticsProtocol> analyticsRef = NULL;
+(void) registerAPIforAnalytics:(id<PBAnalyticsProtocol>) aApi
{
    analyticsRef = aApi;
    // call store country once to cache the value at launch
    _storeCountry();
}

@end

extern "C" {
    
    void _addDefaultEventParameter(const char* name, const char* value) {
        [analyticsRef addDefaultEventParameter:@(name) withValue:@(value)];
    }
    void _trackEventWithProps(const char* eventname, const char* jsonString) {
        NSString *strData = @(jsonString);
        NSData *webData = [strData dataUsingEncoding:NSUTF8StringEncoding];

        NSError *error;
        NSDictionary *jsonDict = [NSJSONSerialization JSONObjectWithData:webData options:0 error:&error];
        NSLog(@"JSON DIct: %@", jsonDict);
        [analyticsRef trackEvent:[NSString stringWithUTF8String:eventname] withProperties:jsonDict];
    }

    void _trackCriticalEventWithProps(const char* eventname, const char* jsonString) {
        NSString *strData = @(jsonString);
        NSData *webData = [strData dataUsingEncoding:NSUTF8StringEncoding];

        NSError *error;
        NSDictionary *jsonDict = [NSJSONSerialization JSONObjectWithData:webData options:0 error:&error];
        NSLog(@"JSON DIct: %@", jsonDict);
        if(jsonDict.count <= 0) jsonDict = nil;
        [analyticsRef trackCriticalEvent:[NSString stringWithUTF8String:eventname] withProperties:jsonDict];
    }
    
    void _trackScreen(const char* screenName) {
        [analyticsRef trackScreen:@(screenName)];
    }
    
    void _trackContentSelection(const char* contentName, const char* contentType) {
        [analyticsRef trackContentSelection:@(contentName) withContentType:@(contentType)];
    }
    
    void _setUserProperty(const char* property, const char* value) {
        [analyticsRef setUserProperty:@(property) withValue:@(value)];
    }
    
    unsigned long _getLaunchCount() {
        return (unsigned long) [analyticsRef getLaunchCount];
    }
    
    unsigned long _getNumSecondsSinceInstall() {
        return (unsigned long)[analyticsRef getNumSecondsSinceInstall];
    }
    
    void _setUserId (const char* userId) {
        [analyticsRef setUserId:@(userId)];
    }

    void _setUserName (const char* userName) {
        [analyticsRef setUserName:@(userName)];
    }

    void _setUserEmail (const char* email) {
        [analyticsRef setEmail:@(email)];
    }

    void _setPhoneNumber (const char* phoneNumber) {
        [analyticsRef setPhoneNumber:@(phoneNumber)];
    }
    
    bool _isSandbox() {
        return [[[[NSBundle mainBundle] appStoreReceiptURL] absoluteString] containsString:@"sandbox"];
    }
}

//
//  NativeAppConfigProxy.m
//  UnityFramework
//
//  Created by James on 01/04/21.
//

#import "NativeAppConfigProxy.h"
#include <string.h>
#include "Utility.h"

@implementation NativeAppConfigAPI

id<PBAppConfigProtocol> appConfigRef = NULL;
+(void) registerAPIforAppConfig:(id<PBAppConfigProtocol>) aApi
{
    appConfigRef = aApi;
}

extern "C" {
    bool _boolValueForKeyWithDefault(const char* key, bool defValue) {
        return [appConfigRef boolValueForKey:[NSString stringWithUTF8String:key] withDefaultValue:defValue];
    }
    
    int _intValueForKeyWithDefault(const char* key, int defValue) {
        return (int)[appConfigRef intValueForKey:[NSString stringWithUTF8String:key] withDefaultValue:defValue];
    }
    
    float _floatValueForKeyWithDefault(const char* key, float defValue) {
        return [appConfigRef floatValueForKey:[NSString stringWithUTF8String:key] withDefaultValue:defValue];
    }
    
    const char* _stringValueForKeyWithDefault(const char* key, const char* defValue) {
        return cStringCopy([appConfigRef stringValueForKey:[NSString stringWithUTF8String:key] withDefaultValue:[NSString stringWithUTF8String:defValue]].UTF8String);
    }
}
@end


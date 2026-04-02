//
//  NativeAppConfigProxy.h
//  UnityFramework
//
//  Created by James on 01/04/21.
//

#import <Foundation/Foundation.h>

NS_ASSUME_NONNULL_BEGIN

// PBAppConfigProtocol defines protocol with methods you want to be called from managed
@protocol PBAppConfigProtocol

@required
- (BOOL)boolValueForKey:(NSString*)keyName withDefaultValue:(BOOL)defaultValue;
- (NSInteger)intValueForKey:(NSString*)keyName withDefaultValue:(NSInteger)defaultValue;
- (float)floatValueForKey:(NSString*)keyName withDefaultValue:(float)defaultValue;
- (NSString*)stringValueForKey:(NSString*)keyName withDefaultValue:(NSString*)defaultValue;

@end

__attribute__ ((visibility("default")))
@interface NativeAppConfigAPI : NSObject

// call it any time after UnityFrameworkLoad to set object implementing NativeCallsProtocol methods
+(void) registerAPIforAppConfig:(id<PBAppConfigProtocol>) aApi;

@end


NS_ASSUME_NONNULL_END

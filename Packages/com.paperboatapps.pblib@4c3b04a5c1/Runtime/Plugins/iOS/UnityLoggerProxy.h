#import <Foundation/Foundation.h>

#ifdef KIDDOPIA
#ifdef __OBJC__
#include <CocoaLumberjack/CocoaLumberjack.h>
static const DDLogLevel unityLogLevel = DDLogLevelDebug;
static const DDLogLevel ddLogLevel = DDLogLevelDebug;
#define DDUnityLogDebug(frmt, ...) LOG_MAYBE(LOG_ASYNC_ENABLED, unityLogLevel, DDLogFlagDebug,   0, nil, __PRETTY_FUNCTION__, frmt, ##__VA_ARGS__)
#define UNITY_LOG(__FORMAT__, ...)  DDUnityLogDebug((@"%s$ " __FORMAT__), __PRETTY_FUNCTION__, ##__VA_ARGS__)
#define COCOS_LOG(msg)  DDLogDebug(msg)


#endif
#else
#define UNITY_LOG  NSLog
#endif

__attribute__ ((visibility("default")))
@interface UnityLoggerAPI : NSObject
+(void)cocosLog:(NSString*)msg;
@end


#import "UnityLoggerProxy.h"
#import "Utility.h"

#ifdef KIDDOPIA

@implementation UnityLoggerAPI
+(void) cocosLog:(NSString*)msg {
    COCOS_LOG(msg);
}
@end

#endif

extern "C" {
	void _debugLog(const char* msg) {
#ifdef KIDDOPIA
        UNITY_LOG(@"%s",msg);
#else
        NSLog(@"%s",msg);
#endif
	}
    
    const char* _getLogFilePath() {
#ifdef KIDDOPIA
        for (id logger in [DDLog allLoggers]) {
            if([logger isKindOfClass:[DDFileLogger class]]) {
                DDFileLogger* fileLogger = (DDFileLogger*)logger;
                for(NSString* logFilePath in [[fileLogger logFileManager] sortedLogFilePaths]) {
                    return cStringCopy(logFilePath.UTF8String);
                    break;
                }
                break;
            }
        }
#endif
        return nullptr;
    }
}


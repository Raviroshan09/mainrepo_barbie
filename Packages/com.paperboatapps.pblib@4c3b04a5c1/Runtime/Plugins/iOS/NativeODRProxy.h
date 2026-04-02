//
//  NativeODRProxy.h
//  UnityFramework
//
//  Created by Kaushik on 17/08/22.
//

#ifndef NativeODRProxy_h
#define NativeODRProxy_h

#ifdef __cplusplus
extern "C" {
#endif
    typedef void (*ResourcesCallbackFunction)(const char* tag, bool available);
#ifdef __cplusplus
}
#endif

@protocol ODRProtocol

@required
- (void)startDownload:(NSString*)tag;
- (BOOL)checkIfResourcesAvailable:(NSString*)tag withFolderName:(NSString*)folderName  withCallback:(void (^)(BOOL resourcesAvailable))completionHandler;
- (int)downloadStatus:(NSString*)tag;
- (float)downloadProgress:(NSString*)tag;
- (NSString*)downloadError:(NSString*)tag;
- (void)cancelDownload:(NSString*)tag;
- (void) terminate;
- (void) releaseResources;
@end

__attribute__ ((visibility("default")))
@interface NativeODRAPI : NSObject

// call it any time after UnityFrameworkLoad to set object implementing NativeCallsProtocol methods
+(void) registerAPIforODR:(id<ODRProtocol>) aApi;
+(void) terminate;
@end

#endif /* NativeODRProxy_h */

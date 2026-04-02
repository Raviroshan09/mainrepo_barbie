//
//  NativeODRProxy.mm
//  Kiddopia
//
//  Created by Ashish Kumar Swain on 17/08/20.
//  Copyright © 2020 Paper Boat Apps. All rights reserved.
//

#import "NativeODRProxy.h"
#include "Utility.h"

ResourcesCallbackFunction resourcesCallbackFunc = NULL;

@implementation NativeODRAPI

id<ODRProtocol> odrRef = NULL;
+(void) registerAPIforODR:(id<ODRProtocol>) aApi
{
    odrRef = aApi;
}

+(void) terminate {
    [odrRef terminate];
}
@end

extern "C" {
    
    void set_delegate(ResourcesCallbackFunction callback) {
        resourcesCallbackFunc = callback;
    }
    
    void _checkIfResourcesAvailable(const char* tag,const char* folderName) {
        __block NSString *_tag = @(tag);
        [odrRef checkIfResourcesAvailable:_tag withFolderName:@(folderName) withCallback:^(BOOL resourcesAvailable) {
            dispatch_async(dispatch_get_main_queue(), ^{
                resourcesCallbackFunc(cStringCopy(_tag.UTF8String),resourcesAvailable);
            });
        }];
    }

    void _startDownload(const char* tag) {
        [odrRef startDownload:@(tag)];
    }

    void _cancelDownload(const char* tag) {
        [odrRef cancelDownload:@(tag)];
    }

    int _downloadStatus(const char* tag){
        return [odrRef downloadStatus:@(tag)];
    }

    float _downloadProgress(const char* tag) {
        return [odrRef downloadProgress:@(tag)];
    }

    const char* _downloadError(const char* tag){
        return cStringCopy([odrRef downloadError:@(tag)].UTF8String);
    }

    void _releaseResources(){
        [odrRef releaseResources];
    }

}

//
//  KiddopiaODRManager.m
//  Kiddopia
//
//  Created by Kaushik on 17/08/22.
//

#import "KiddopiaODRManager.h"
#import <UnityFramework/NativeODRProxy.h>
#import <UnityFramework/UnityLoggerProxy.h>

#ifdef KIDDOPIA
#import <UnityFramework/KiddopiaUnityAnalytics.h>
#import <UnityFramework/FirebaseCrashlyticsHelper.h>
#endif

typedef enum {
    UNKNOWN,
    DOWNLOADING,
    CANCELLED,
    FAILED,
    SUCCESSFULL
} ODRDownloadStatus;

#define UNITY_LOG NSLog

@interface PBBundleResourceRequest : NSBundleResourceRequest
@property (nonatomic,strong) NSString* tag;
@property (nonatomic,strong) NSString* error;
@property (nonatomic,assign) ODRDownloadStatus status;
@end

@implementation PBBundleResourceRequest

- (instancetype)initWithTag:(NSString*)tag {

    if(self = [super initWithTags:[NSSet setWithObjects: tag, nil]]) {
        self.tag = tag;
        self.error = nil;
        self.status = ODRDownloadStatus::UNKNOWN;
    }
    UNITY_LOG(@"[%@] tag: %@",self,tag);
    return self;
}

- (void)conditionallyBeginAccessingResourcesWithCompletionHandler:(void (^)(BOOL))completionHandler {
    UNITY_LOG(@"tag: %@",self.tag);
    [super conditionallyBeginAccessingResourcesWithCompletionHandler:^(BOOL resourcesAvailable){
        UNITY_LOG(@"Resources %@ for tag: %@",resourcesAvailable?@"found":@"not found",self.tag);
        completionHandler(resourcesAvailable);
    }];
}

- (void)beginAccessingResourcesWithCompletionHandler:(void (^)(NSError * _Nullable))completionHandler {
    UNITY_LOG(@"tag: %@",self.tag);
    self.status = ODRDownloadStatus::DOWNLOADING;
    [super beginAccessingResourcesWithCompletionHandler:^(NSError * _Nullable error) {
        UNITY_LOG(@"Download %@ for tag: %@, progress: %.2f",(error==nil)?@"succeeded":(error.code == NSUserCancelledError)?@"cancelled":[NSString stringWithFormat:@"failed [%@]",error.localizedDescription],self.tag,self.progress.fractionCompleted);
        dispatch_async(dispatch_get_main_queue(), ^{
            if(!error) {
                self.status = ODRDownloadStatus::SUCCESSFULL;
                [[NSBundle mainBundle] setPreservationPriority:1.0 forTags:[NSSet setWithObject:self.tag]];
#ifdef KIDDOPIA
                [[KiddopiaUnityAnalytics sharedInstance] trackEvent:@"ODRPackageDownloadSuccessful" withProperties:@{@"package":self.tag}];
#endif
            } else if(error.code == NSUserCancelledError) {
                self.status = ODRDownloadStatus::CANCELLED;
#ifdef KIDDOPIA
                [[KiddopiaUnityAnalytics sharedInstance] trackEvent:@"ODRPackageDownloadCancelled" withProperties:@{@"package":self.tag}];
#endif
            } else {
                self.status = ODRDownloadStatus::FAILED;
                self.error = @"Make sure you are connected to the internet and have sufficient free space on your device.";
                dispatch_async(dispatch_get_main_queue(), ^{
                    //[[FIRCrashlytics crashlytics] recordError:error];
                });
#ifdef KIDDOPIA
                long long freeSpace = [[[[NSFileManager defaultManager] attributesOfFileSystemForPath:NSHomeDirectory() error:nil] objectForKey:NSFileSystemFreeSize] longLongValue];
                unsigned long long freeSpaceMB = (unsigned long long)round((freeSpace * 1.0 / (1000 * 1000)));
                NSString* freeSpaceStr = [NSString stringWithFormat:@"%lluMB",freeSpaceMB];
                [[KiddopiaUnityAnalytics sharedInstance] trackEvent:@"ODRPackageDownloadFailed" withProperties:@{@"package":self.tag,
                                                                                                                 @"freeSpace":freeSpaceStr,
                                                                                                                 @"errorCode":@(error.code),
                                                                                                                 @"error":error.localizedDescription}];
#endif
            }
        });
    }];
#ifdef KIDDOPIA
    [[KiddopiaUnityAnalytics sharedInstance] trackEvent:@"ODRPackageDownloadStarted" withProperties:@{@"package":self.tag}];
#endif
}

- (void)endAccessingResources {
    UNITY_LOG(@"tag: %@",self.tag);
    [super endAccessingResources];
}

- (void)dealloc {
    UNITY_LOG(@"[%@] tag: %@",self,self.tag);
}

@end

PBBundleResourceRequest* conditionalResourceRequest = nil;
NSMutableDictionary* downloadRequests = [NSMutableDictionary dictionary];
NSMutableDictionary* accessRequests = [NSMutableDictionary dictionary];

@interface KiddopiaODRManager () <ODRProtocol>

@end


@implementation KiddopiaODRManager

+(instancetype) sharedInstance {
    static dispatch_once_t p = 0;
    __strong static id _sharedObject = nil;
    dispatch_once(&p, ^{
        _sharedObject = [[[self class] alloc] init];
    });
    return _sharedObject;
}

-(id) init {
    if(self = [super init]) {
        [NativeODRAPI registerAPIforODR:self];

#ifdef KIDDOPIA
        // NSString* packages[] = {@"jrchef_cake",@"jrchef_cocos2d",@"jrchef_fries",@"jrchef_gummies",@"jrchef_pancake",@"jrchef_waffles",@"jrchef_pizza",@"jrchef_smoothie",@"jrchef_popsicle",@"jrchef_icecream",@"jrchef_churros",
        //     @"slimeblast", @"alphabricks",@"candyrun", @"balloonpop", @"captainkiddrush", @"captainkiddgo",@"spellosaurus",@"colorblast",@"kiddkart",@"supergoals",
        //     @"buzzlefree",@"buzzlepaid",@"ktv",@"mypetbuddy",@"ktown",@"alex",@"communityhelpersfree",@"communityhelperspaid",@"pixiedust",@"mathwhiz",@"lingoland",
        //     @"stylecity",
        //     @"rocketrescue",@"tangram", @"codequest",@"pathpuzzle",
        //     @"fta",
        //     @"jrchef",
        //     @"funnycammy",
        //     @"coloringpad",
        //     @"ckbuddy",
        //     @"buildyourhome"
        // };
        // for (NSString* package : packages) {
        //     [self checkIfResourcesAvailable:package withFolderName:@"" withCallback:^(BOOL resourcesAvailable) {
        //         if(!resourcesAvailable)
        //             [self startDownload:package];
        //     }];
        // }
#endif
    }
    return self;
}

-(void) terminate {
    [downloadRequests removeAllObjects];
    [accessRequests removeAllObjects];
    UNITY_LOG(@"");
}

-(void)startDownload:(NSString*)tag {
    PBBundleResourceRequest* downloadResourceRequest = [downloadRequests objectForKey:tag];
    if(downloadResourceRequest == nil || downloadResourceRequest.error != nil) {
        downloadResourceRequest = [[PBBundleResourceRequest alloc] initWithTag:tag];
        [downloadResourceRequest setLoadingPriority:NSBundleResourceRequestLoadingPriorityUrgent];
        [downloadRequests setObject:downloadResourceRequest forKey:tag];
        //[downloadResourceRequest endAccessingResources];
        [downloadResourceRequest beginAccessingResourcesWithCompletionHandler:^(NSError * _Nullable error) {
        }];
        UNITY_LOG(@"- created new download request for package: %s",tag.UTF8String);
    } else {
        UNITY_LOG(@"- download already in progress for package: %s",tag.UTF8String);
    }
}

- (BOOL)checkIfResourcesAvailable:(NSString*)tag withFolderName:(NSString*)folderName withCallback:(void (^)(BOOL resourcesAvailable))completionHandler {
    if(![folderName isEqualToString:@""] && [[NSBundle mainBundle] pathForResource:folderName ofType:nil]) {
        UNITY_LOG(@"package [%@] already loaded",tag);
        completionHandler(true);
        return FALSE;
    }

    if([accessRequests objectForKey:tag]) {
        completionHandler(true);
        return YES;
    }

    if([downloadRequests objectForKey:tag]) {
        if([self downloadStatus:tag] != ODRDownloadStatus::SUCCESSFULL) {
            completionHandler(false);
        } else {
            if(![folderName isEqualToString:@""] && ![[NSBundle mainBundle] pathForResource:folderName ofType:nil]) {
                UNITY_LOG(@"package [%@] downloaded but folder not found",tag);
                completionHandler(false);
                return FALSE;
            } else {
                UNITY_LOG(@"package [%@] already loaded",tag);
                completionHandler(true);
                return YES;
            }
        }
        return YES;
    }

    PBBundleResourceRequest *conditionalResourceRequest = [[PBBundleResourceRequest alloc] initWithTag:tag];
    [conditionalResourceRequest conditionallyBeginAccessingResourcesWithCompletionHandler:^(BOOL resourcesAvailable) {
        if(resourcesAvailable) {
            if([folderName isEqualToString:@""]) {
                PBBundleResourceRequest *oldRequest = accessRequests[tag];
                [accessRequests setObject:conditionalResourceRequest forKey:tag];
                oldRequest = nil;
                completionHandler(true);
            } else if([[NSBundle mainBundle] pathForResource:folderName ofType:nil]) {
                PBBundleResourceRequest *oldRequest = accessRequests[tag];
                [accessRequests setObject:conditionalResourceRequest forKey:tag];
                oldRequest = nil;
                completionHandler(true);
            } else {
                UNITY_LOG(@"ODRPackageCorruptionDetected - folder [%@] not found in package [%@]", folderName, tag);
#ifdef KIDDOPIA
                dispatch_async(dispatch_get_main_queue(), ^{
                    [FirebaseCrashlyticsHelper logExceptionWithDomain:@"ODRPackageCorruptionDetected" code:1 userInfo:@{
                        @"package":tag,
                    }];
                });

                //PBAnalytics::getInstance()->trackEventWithProperties("ODRPackageCorruptionDetected", {{"package", std::string([tag UTF8String])}});
#endif
                completionHandler(false);
            }
        } else {
            completionHandler(false);
        }
    }];
    return FALSE;
}

- (int)downloadStatus:(NSString*)tag {
    PBBundleResourceRequest* downloadRequest = [downloadRequests objectForKey:tag];
    if(downloadRequest != nil) {
        return downloadRequest.status;
    } else {
        return ODRDownloadStatus::UNKNOWN;
    }
}

- (float)downloadProgress:(NSString*)tag {
    PBBundleResourceRequest* downloadRequest = [downloadRequests objectForKey:tag];
    if(downloadRequest != nil && downloadRequest.status == ODRDownloadStatus::DOWNLOADING && downloadRequest.error == nil) {
        float percent;
        percent = (float)downloadRequest.progress.fractionCompleted;
        return percent * 100.0f;
    } else {
        return -1;
    }
}

- (NSString*)downloadError:(NSString*)tag {
    PBBundleResourceRequest* downloadRequest = [downloadRequests objectForKey:tag];
    if(downloadRequest != nil && downloadRequest.status == ODRDownloadStatus::FAILED && downloadRequest.error != nil) {
        return downloadRequest.error;
    } else {
        return @"";
    }
}

- (void)cancelDownload:(NSString*)tag {
    UNITY_LOG(@" - for package: %s",tag.UTF8String);
    PBBundleResourceRequest* downloadRequest = [downloadRequests objectForKey:tag];
    if(downloadRequest != nil) {
        [downloadRequest.progress cancel];
    }
}

-(void)resourcesNotFoundEror:(NSString*)gameName {
    UNITY_LOG(@"Resources Not Found Error.");
#ifdef KIDDOPIA
    [FirebaseCrashlyticsHelper logExceptionWithDomain:@"ODRPackageResourcesNotFound" code:1000 userInfo:@{
        @"gameName":gameName,
    }];
#endif
}

- (void)releaseResources {
    [accessRequests removeAllObjects];

    for(PBBundleResourceRequest * request in downloadRequests.allValues) {
        if(request.status == ODRDownloadStatus::SUCCESSFULL) {
            [downloadRequests removeObjectForKey:request.tag];
        }
    }

}

@end

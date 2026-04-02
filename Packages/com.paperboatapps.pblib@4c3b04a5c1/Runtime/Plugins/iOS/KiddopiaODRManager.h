//
//  KiddopiaODRManager.h
//  Kiddopia
//
//  Created by Kaushik on 17/08/22.
//

#import <Foundation/Foundation.h>

NS_ASSUME_NONNULL_BEGIN

__attribute__ ((visibility("default")))
@interface KiddopiaODRManager : NSObject

+(instancetype) sharedInstance;
-(void)startDownload:(NSString*)tag;
- (BOOL)checkIfResourcesAvailable:(NSString*)tag withFolderName:(NSString*)folderName withCallback:(void (^)(BOOL resourcesAvailable))completionHandler;
- (int)downloadStatus:(NSString*)tag;
- (float)downloadProgress:(NSString*)tag;
- (NSString*)downloadError:(NSString*)tag;
- (void)cancelDownload:(NSString*)tag;
- (void)resourcesNotFoundEror:(NSString*)gameName;
@end

NS_ASSUME_NONNULL_END

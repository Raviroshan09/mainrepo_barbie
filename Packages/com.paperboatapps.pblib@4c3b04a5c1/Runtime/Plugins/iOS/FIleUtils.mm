//
//  FIleUtils.m
//  UnityFramework
//
//  Created by Kaushik Poria on 19/09/22.
//

extern "C" {
    bool _isFileExist (const char* filePath) {
        return [[NSBundle mainBundle] pathForResource:@(filePath) ofType:nil];
    }
}

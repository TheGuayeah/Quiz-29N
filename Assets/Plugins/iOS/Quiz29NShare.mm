// Native share sheet for iOS, called from ShareService.cs.
#import <UIKit/UIKit.h>

extern UIViewController* UnityGetGLViewController();

extern "C" void _Quiz29N_Share(const char* text)
{
    NSString* message = [NSString stringWithUTF8String:text];
    UIActivityViewController* sheet = [[UIActivityViewController alloc] initWithActivityItems:@[message]
                                                                        applicationActivities:nil];
    UIViewController* root = UnityGetGLViewController();

    // iPad presents the sheet as a popover and needs an anchor.
    sheet.popoverPresentationController.sourceView = root.view;
    sheet.popoverPresentationController.sourceRect = CGRectMake(CGRectGetMidX(root.view.bounds),
                                                                CGRectGetMidY(root.view.bounds), 1, 1);
    [root presentViewController:sheet animated:YES completion:nil];
}

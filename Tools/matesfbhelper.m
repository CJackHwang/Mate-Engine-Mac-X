// 基于 saivinay1805 的 5a2310a6，将 AppKit 事件循环隔离在独立进程中。
#import <Cocoa/Cocoa.h>
#import <UniformTypeIdentifiers/UniformTypeIdentifiers.h>

static void configureTypes(NSSavePanel *panel, NSString *extensions) {
    NSMutableArray<UTType *> *types = [NSMutableArray array];
    for (NSString *ext in [extensions componentsSeparatedByString:@","]) {
        if (!ext.length || [ext isEqualToString:@"*"]) return;
        UTType *type = [UTType typeWithFilenameExtension:ext];
        if (type) [types addObject:type];
    }
    if (types.count) panel.allowedContentTypes = types;
}

static void emit(NSURL *url) {
    if (!url.isFileURL) return;
    fputs(url.path.UTF8String, stdout);
    fputc(0, stdout);
}

int main(void) {
    @autoreleasepool {
        NSDictionary *env = NSProcessInfo.processInfo.environment;
        NSString *mode = env[@"MATE_MODE"];
        BOOL save = [mode isEqualToString:@"save"];
        BOOL folder = [mode isEqualToString:@"folder"];
        if (!save && !folder && ![mode isEqualToString:@"open"]) return 2;

        [NSApplication sharedApplication];
        [NSApp setActivationPolicy:NSApplicationActivationPolicyAccessory];
        [NSApp finishLaunching];
        NSSavePanel *panel = save ? NSSavePanel.savePanel : NSOpenPanel.openPanel;
        panel.level = 1000;
        panel.message = env[@"MATE_TITLE"] ?: @"";
        if ([env[@"MATE_DIR"] length])
            panel.directoryURL = [NSURL fileURLWithPath:env[@"MATE_DIR"] isDirectory:YES];
        if (!folder) configureTypes(panel, env[@"MATE_TYPES"]);
        if (save) {
            panel.nameFieldStringValue = env[@"MATE_NAME"] ?: @"";
        } else {
            NSOpenPanel *open = (NSOpenPanel *)panel;
            open.canChooseDirectories = folder;
            open.canChooseFiles = !folder;
            open.allowsMultipleSelection = [env[@"MATE_MULTI"] boolValue];
        }
        [NSApp activateIgnoringOtherApps:YES];
        if ([panel runModal] != NSModalResponseOK) return 0;
        if (save) emit(panel.URL);
        else for (NSURL *url in ((NSOpenPanel *)panel).URLs) emit(url);
        return 0;
    }
}

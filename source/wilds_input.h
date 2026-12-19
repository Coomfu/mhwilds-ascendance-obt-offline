#pragma once

#include <windows.h>
#include <string>

namespace wilds_input {

constexpr unsigned int appId = 2246340;
constexpr wchar_t manifest[] = L"\\actionManifest\\steam_input_manifest.vdf";

struct SteamSession {
    bool (__cdecl *isRunning)() = nullptr;
    bool (__cdecl *init)() = nullptr;
    void (__cdecl *shutdown)() = nullptr;
    void (__cdecl *runCallbacks)() = nullptr;
    void* (__cdecl *utils)() = nullptr;
    unsigned int (__cdecl *getAppId)(void*) = nullptr;
    void* (__cdecl *getInput)() = nullptr;
    bool (__cdecl *setManifest)(void*, const char*) = nullptr;

    bool Load(HMODULE module) {
        if (!module) {
            return false;
        }
        isRunning = reinterpret_cast<decltype(isRunning)>(GetProcAddress(module, "SteamAPI_IsSteamRunning"));
        init = reinterpret_cast<decltype(init)>(GetProcAddress(module, "SteamAPI_Init"));
        shutdown = reinterpret_cast<decltype(shutdown)>(GetProcAddress(module, "SteamAPI_Shutdown"));
        runCallbacks = reinterpret_cast<decltype(runCallbacks)>(GetProcAddress(module, "SteamAPI_RunCallbacks"));
        utils = reinterpret_cast<decltype(utils)>(GetProcAddress(module, "SteamAPI_SteamUtils_v010"));
        getAppId = reinterpret_cast<decltype(getAppId)>(GetProcAddress(module, "SteamAPI_ISteamUtils_GetAppID"));
        getInput = reinterpret_cast<decltype(getInput)>(GetProcAddress(module, "SteamAPI_SteamInput_v006"));
        setManifest = reinterpret_cast<decltype(setManifest)>(
            GetProcAddress(module, "SteamAPI_ISteamInput_SetInputActionManifestFilePath"));
        return isRunning && init && shutdown && runCallbacks && utils && getAppId &&
               getInput && setManifest;
    }

    const wchar_t* Start() const {
        if (!isRunning()) {
            return L"steam_not_running";
        }
        if (!init()) {
            return L"init_failed";
        }
        void* steamUtils = utils();
        if (!steamUtils || getAppId(steamUtils) != appId) {
            shutdown();
            return L"wrong_appid";
        }
        return nullptr;
    }
};

}

struct SdlGamepads {
    HMODULE module = nullptr;
    SDL_Gamepad* pad = nullptr;
    bool attempted = false;
    bool ready = false;
    bool dualSense = false;
    static constexpr SDL_GamepadButton paddles[] = {
        SDL_GAMEPAD_BUTTON_LEFT_PADDLE1, SDL_GAMEPAD_BUTTON_RIGHT_PADDLE1,
        SDL_GAMEPAD_BUTTON_LEFT_PADDLE2, SDL_GAMEPAD_BUTTON_RIGHT_PADDLE2
    };
    bool gyro = false;
    bool accel = false;
    int fingers = 0;
    ULONGLONG nextScan = 0;
    std::vector<SDL_JoystickID> standardPads;

    decltype(&SDL_InitSubSystem) InitSubSystem = nullptr;
    decltype(&SDL_QuitSubSystem) QuitSubSystem = nullptr;
    decltype(&SDL_SetHint) SetHint = nullptr;
    decltype(&SDL_GetGamepads) GetGamepads = nullptr;
    decltype(&SDL_GetGamepadTypeForID) GetGamepadTypeForID = nullptr;
    decltype(&SDL_OpenGamepad) OpenGamepad = nullptr;
    decltype(&SDL_CloseGamepad) CloseGamepad = nullptr;
    decltype(&SDL_GamepadConnected) GamepadConnected = nullptr;
    decltype(&SDL_UpdateGamepads) UpdateGamepads = nullptr;
    decltype(&SDL_GetGamepadButton) GetGamepadButton = nullptr;
    decltype(&SDL_GamepadHasButton) GamepadHasButton = nullptr;
    decltype(&SDL_GetGamepadAxis) GetGamepadAxis = nullptr;
    decltype(&SDL_GetNumGamepadTouchpadFingers) GetNumGamepadTouchpadFingers = nullptr;
    decltype(&SDL_GetGamepadTouchpadFinger) GetGamepadTouchpadFinger = nullptr;
    decltype(&SDL_SetGamepadSensorEnabled) SetGamepadSensorEnabled = nullptr;
    decltype(&SDL_GetGamepadSensorData) GetGamepadSensorData = nullptr;
    decltype(&SDL_SetGamepadEventsEnabled) SetGamepadEventsEnabled = nullptr;
    decltype(&SDL_SetJoystickEventsEnabled) SetJoystickEventsEnabled = nullptr;
    decltype(&SDL_GetError) GetError = nullptr;
    decltype(&SDL_free) free = nullptr;

    template <typename Function>
    bool Resolve(Function& target, const char* name) {
        target = reinterpret_cast<Function>(GetProcAddress(module, name));
        if (!target) {
            LogLine("STEAM INPUT SDL missing export=%s\n", name);
        }
        return target != nullptr;
    }

    bool Start() {
        if (attempted) {
            return ready;
        }
        attempted = true;
        EnsureShimDir();
        const std::wstring path = g_shimDir + L"\\SDL3.dll";
        module = LoadLibraryExW(path.c_str(), nullptr,
                                LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR | LOAD_LIBRARY_SEARCH_SYSTEM32);
        if (!module) {
            LogLine("STEAM INPUT SDL unavailable error=%lu\n", GetLastError());
            return false;
        }
        if (!Resolve(InitSubSystem, "SDL_InitSubSystem") ||
            !Resolve(QuitSubSystem, "SDL_QuitSubSystem") ||
            !Resolve(SetHint, "SDL_SetHint") ||
            !Resolve(GetGamepads, "SDL_GetGamepads") ||
            !Resolve(GetGamepadTypeForID, "SDL_GetGamepadTypeForID") ||
            !Resolve(OpenGamepad, "SDL_OpenGamepad") ||
            !Resolve(CloseGamepad, "SDL_CloseGamepad") ||
            !Resolve(GamepadConnected, "SDL_GamepadConnected") ||
            !Resolve(UpdateGamepads, "SDL_UpdateGamepads") ||
            !Resolve(GetGamepadButton, "SDL_GetGamepadButton") ||
            !Resolve(GamepadHasButton, "SDL_GamepadHasButton") ||
            !Resolve(GetGamepadAxis, "SDL_GetGamepadAxis") ||
            !Resolve(GetNumGamepadTouchpadFingers, "SDL_GetNumGamepadTouchpadFingers") ||
            !Resolve(GetGamepadTouchpadFinger, "SDL_GetGamepadTouchpadFinger") ||
            !Resolve(SetGamepadSensorEnabled, "SDL_SetGamepadSensorEnabled") ||
            !Resolve(GetGamepadSensorData, "SDL_GetGamepadSensorData") ||
            !Resolve(SetGamepadEventsEnabled, "SDL_SetGamepadEventsEnabled") ||
            !Resolve(SetJoystickEventsEnabled, "SDL_SetJoystickEventsEnabled") ||
            !Resolve(GetError, "SDL_GetError") ||
            !Resolve(free, "SDL_free")) {
            return false;
        }
        SetHint(SDL_HINT_JOYSTICK_HIDAPI_PS5, "1");
        SetHint(SDL_HINT_JOYSTICK_ENHANCED_REPORTS, "1");
        if (!InitSubSystem(SDL_INIT_GAMEPAD)) {
            LogLine("STEAM INPUT SDL init failed: %s\n", GetError());
            return false;
        }
        SetGamepadEventsEnabled(false);
        SetJoystickEventsEnabled(false);
        ready = true;
        return true;
    }

    void Close() {
        if (pad) {
            CloseGamepad(pad);
            pad = nullptr;
        }
        nextScan = 0;
    }

    void Shutdown() {
        Close();
        if (ready) {
            QuitSubSystem(SDL_INIT_GAMEPAD);
        }
        if (module) {
            FreeLibrary(module);
        }
        *this = {};
    }

    bool Connect() {
        if (!Start()) {
            return false;
        }
        const ULONGLONG now = GetTickCount64();
        if (!pad && now < nextScan) {
            return false;
        }
        UpdateGamepads();
        if (pad && !GamepadConnected(pad)) {
            Close();
        }
        if (pad && (dualSense || now < nextScan)) {
            return true;
        }
        nextScan = now + 1000;
        int count = 0;
        SDL_JoystickID* devices = GetGamepads(&count);
        if (!devices) {
            return pad != nullptr;
        }
        standardPads.erase(std::remove_if(standardPads.begin(), standardPads.end(),
            [&](SDL_JoystickID id) {
                return std::find(devices, devices + count, id) == devices + count;
            }), standardPads.end());
        for (int index = 0; index < count; ++index) {
            if (GetGamepadTypeForID(devices[index]) == SDL_GAMEPAD_TYPE_PS5) {
                if (SDL_Gamepad* preferred = OpenGamepad(devices[index])) {
                    Close();
                    pad = preferred;
                    dualSense = true;
                    break;
                }
            }
        }
        for (int index = 0; index < count && !pad; ++index) {
            if (std::find(standardPads.begin(), standardPads.end(), devices[index]) != standardPads.end()) {
                continue;
            }
            SDL_Gamepad* candidate = OpenGamepad(devices[index]);
            if (!candidate) {
                continue;
            }
            for (auto key : paddles) {
                if (GamepadHasButton(candidate, key)) {
                    pad = candidate;
                    dualSense = false;
                    break;
                }
            }
            if (!pad) {
                standardPads.push_back(devices[index]);
                CloseGamepad(candidate);
            }
        }
        free(devices);
        if (!pad || !dualSense) {
            return pad != nullptr;
        }
        gyro = SetGamepadSensorEnabled(pad, SDL_SENSOR_GYRO, true);
        accel = SetGamepadSensorEnabled(pad, SDL_SENSOR_ACCEL, true);
        fingers = GetNumGamepadTouchpadFingers(pad, 0);
        LogLine("STEAM INPUT SDL DualSense gyro=%d accel=%d fingers=%d\n", gyro, accel, fingers);
        UpdateGamepads();
        return true;
    }

    void ReadMotion(SDL_SensorType type, float scale, float& right, float& forward, float& up) {
        float values[3]{};
        if (GetGamepadSensorData(pad, type, values, 3)) {
            right = std::clamp(values[0] * scale, -32767.0f, 32767.0f);
            forward = std::clamp(-values[2] * scale, -32767.0f, 32767.0f);
            up = std::clamp(values[1] * scale, -32767.0f, 32767.0f);
        }
    }

    bool Poll(OfflineInputState& state) {
        if (!Connect()) {
            return false;
        }
        state = {};
        state.connected = true;
        state.dualSense = dualSense;
        state.sdlPaddlePad = !dualSense;
        auto button = [&](SDL_GamepadButton key) { return GetGamepadButton(pad, key); };
        auto stick = [&](SDL_GamepadAxis axis) {
            return static_cast<uint8_t>((GetGamepadAxis(pad, axis) + 32768) >> 8);
        };
        auto trigger = [&](SDL_GamepadAxis axis) {
            return static_cast<uint8_t>((std::max)(0, int(GetGamepadAxis(pad, axis))) >> 7);
        };
        state.leftX = stick(SDL_GAMEPAD_AXIS_LEFTX);
        state.leftY = stick(SDL_GAMEPAD_AXIS_LEFTY);
        state.rightX = stick(SDL_GAMEPAD_AXIS_RIGHTX);
        state.rightY = stick(SDL_GAMEPAD_AXIS_RIGHTY);
        state.leftTrigger = trigger(SDL_GAMEPAD_AXIS_LEFT_TRIGGER);
        state.rightTrigger = trigger(SDL_GAMEPAD_AXIS_RIGHT_TRIGGER);
        state.up = button(SDL_GAMEPAD_BUTTON_DPAD_UP);
        state.down = button(SDL_GAMEPAD_BUTTON_DPAD_DOWN);
        state.left = button(SDL_GAMEPAD_BUTTON_DPAD_LEFT);
        state.right = button(SDL_GAMEPAD_BUTTON_DPAD_RIGHT);
        state.cross = button(SDL_GAMEPAD_BUTTON_SOUTH);
        state.circle = button(SDL_GAMEPAD_BUTTON_EAST);
        state.square = button(SDL_GAMEPAD_BUTTON_WEST);
        state.triangle = button(SDL_GAMEPAD_BUTTON_NORTH);
        state.l1 = button(SDL_GAMEPAD_BUTTON_LEFT_SHOULDER);
        state.r1 = button(SDL_GAMEPAD_BUTTON_RIGHT_SHOULDER);
        state.l3 = button(SDL_GAMEPAD_BUTTON_LEFT_STICK);
        state.r3 = button(SDL_GAMEPAD_BUTTON_RIGHT_STICK);
        state.create = button(SDL_GAMEPAD_BUTTON_BACK);
        state.options = button(SDL_GAMEPAD_BUTTON_START);
        for (size_t index = 0; index < std::size(paddles); ++index) {
            if (button(paddles[index])) {
                state.paddles |= 1u << index;
            }
        }
        if (!dualSense) {
            return true;
        }
        state.touchpad = button(SDL_GAMEPAD_BUTTON_TOUCHPAD);
        state.ps = button(SDL_GAMEPAD_BUTTON_GUIDE);
        state.mute = button(SDL_GAMEPAD_BUTTON_MISC1);
        for (int finger = 0; finger < fingers; ++finger) {
            bool down = false;
            float horizontal = 0.0f, vertical = 0.0f;
            if (GetGamepadTouchpadFinger(pad, 0, finger, &down, &horizontal, &vertical, nullptr) &&
                down) {
                state.touchActive = true;
                state.touchX = horizontal * 2.0f - 1.0f;
                state.touchY = 1.0f - vertical * 2.0f;
                break;
            }
        }
        if (gyro) {
            ReadMotion(SDL_SENSOR_GYRO, 32767.0f * 180.0f / (2000.0f * kInputPi),
                       state.gyroX, state.gyroY, state.gyroZ);
        }
        if (accel) {
            ReadMotion(SDL_SENSOR_ACCEL, 32767.0f / (2.0f * SDL_STANDARD_GRAVITY),
                       state.accelX, state.accelY, state.accelZ);
        }
        return true;
    }
};

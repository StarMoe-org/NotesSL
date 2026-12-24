package jp.fromtyo;

import android.os.Build;
import android.os.VibrationEffect;
import android.os.Vibrator;
import android.os.VibratorManager;
import android.view.View;
import com.unity3d.player.UnityPlayer;

public class HapticFeedbacker {
    private static final int TYPE_CLOCK_TICK = 4;
    private static final int TYPE_CONFIRM = 14;
    private static final int TYPE_CONTEXT_CLICK = 5;
    private static final int TYPE_EFFECT_CLICK = 10;
    private static final int TYPE_EFFECT_DOUBLE_CLICK = 11;
    private static final int TYPE_EFFECT_HEAVY_CLICK = 13;
    private static final int TYPE_EFFECT_TICK = 12;
    private static final int TYPE_KEYBOARD_PRESS = 6;
    private static final int TYPE_KEYBOARD_RELEASE = 7;
    private static final int TYPE_KEYBOARD_TAP = 2;
    private static final int TYPE_LONG_PRESS = 1;
    private static final int TYPE_NONE = 0;
    private static final int TYPE_REJECT = 15;
    private static final int TYPE_TEXT_HANDLE_MOVE = 9;
    private static final int TYPE_VIRTUAL_KEY = 3;
    private static final int TYPE_VIRTUAL_KEY_RELEASE = 8;
    private static View cachedDecorView;
    private static Vibrator cachedVibrator;
    private static boolean hasAmplitudeControl;
    private static boolean vibratorInitialized;

    private static int resolveHapticConstant(int i) {
        if (i == 14) {
            return Build.VERSION.SDK_INT >= 30 ? 16 : 0;
        }
        if (i == 15) {
            return Build.VERSION.SDK_INT >= 30 ? 17 : 0;
        }
        switch (i) {
            case 1:
                return 0;
            case 2:
                return 3;
            case 3:
                return 1;
            case 4:
                return 4;
            case 5:
                return 6;
            case 6:
                return Build.VERSION.SDK_INT >= 27 ? 3 : -1;
            case 7:
                return Build.VERSION.SDK_INT >= 27 ? 7 : -1;
            case 8:
                return Build.VERSION.SDK_INT >= 27 ? 8 : -1;
            case 9:
                return Build.VERSION.SDK_INT >= 27 ? 9 : -1;
            default:
                return -1;
        }
    }

    private static void ensureVibrator() {
        if (vibratorInitialized || UnityPlayer.currentActivity == null) {
            return;
        }
        vibratorInitialized = true;
        if (Build.VERSION.SDK_INT >= 31) {
            VibratorManager vibratorManager = (VibratorManager) UnityPlayer.currentActivity.getSystemService("vibrator_manager");
            if (vibratorManager != null) {
                cachedVibrator = vibratorManager.getDefaultVibrator();
            }
        } else {
            cachedVibrator = (Vibrator) UnityPlayer.currentActivity.getSystemService("vibrator");
        }
        if (cachedVibrator != null) {
            hasAmplitudeControl = cachedVibrator.hasAmplitudeControl();
        }
    }

    private static View getDecorView() {
        View view = cachedDecorView;
        if (view != null) {
            return view;
        }
        if (UnityPlayer.currentActivity == null) {
            return null;
        }
        View viewPeekDecorView = UnityPlayer.currentActivity.getWindow().peekDecorView();
        cachedDecorView = viewPeekDecorView;
        return viewPeekDecorView;
    }

    public static void generate(int i) {
        View decorView;
        if (i <= 0) {
            return;
        }
        if (i >= 10) {
            generateAdvanced(i, 255);
            return;
        }
        int iResolveHapticConstant = resolveHapticConstant(i);
        if (iResolveHapticConstant >= 0 && (decorView = getDecorView()) != null) {
            decorView.performHapticFeedback(iResolveHapticConstant, 2);
        }
    }

    public static void generateAdvanced(int i, int i2) {
        VibrationEffect vibrationEffectResolveVibrationEffect;
        ensureVibrator();
        Vibrator vibrator = cachedVibrator;
        if (vibrator == null || !vibrator.hasVibrator() || (vibrationEffectResolveVibrationEffect = resolveVibrationEffect(i, i2)) == null) {
            return;
        }
        cachedVibrator.vibrate(vibrationEffectResolveVibrationEffect);
    }

    private static VibrationEffect resolveVibrationEffect(int i, int i2) {
        int iMax = hasAmplitudeControl ? Math.max(1, Math.min(255, i2)) : 255;
        switch (i) {
            case 10:
                if (Build.VERSION.SDK_INT >= 29) {
                    return VibrationEffect.createPredefined(0);
                }
                return VibrationEffect.createOneShot(20L, iMax);
            case 11:
                if (Build.VERSION.SDK_INT >= 29) {
                    return VibrationEffect.createPredefined(1);
                }
                return VibrationEffect.createOneShot(30L, iMax);
            case 12:
                if (Build.VERSION.SDK_INT >= 29) {
                    return VibrationEffect.createPredefined(2);
                }
                return VibrationEffect.createOneShot(10L, iMax);
            case 13:
                if (Build.VERSION.SDK_INT >= 29) {
                    return VibrationEffect.createPredefined(5);
                }
                return VibrationEffect.createOneShot(30L, iMax);
            default:
                return VibrationEffect.createOneShot(20L, iMax);
        }
    }

    private static void generateFallback(int i) {
        switch (i) {
            case 10:
            case 12:
                generate(3);
                break;
            case 11:
            case 13:
                generate(5);
                break;
        }
    }

    public static void generateCustomOneShot(int i, int i2) {
        ensureVibrator();
        if (cachedVibrator == null) {
            return;
        }
        cachedVibrator.vibrate(VibrationEffect.createOneShot(Math.max(1, i), hasAmplitudeControl ? Math.max(1, Math.min(255, i2)) : 255));
    }

    public static void generatePrimitive(int i, float f) {
        if (Build.VERSION.SDK_INT < 30) {
            return;
        }
        ensureVibrator();
        if (cachedVibrator == null) {
            return;
        }
        try {
            cachedVibrator.vibrate(VibrationEffect.startComposition().addPrimitive(i, f).compose());
        } catch (Exception unused) {
        }
    }

    public static void release() {
        cachedDecorView = null;
    }
}

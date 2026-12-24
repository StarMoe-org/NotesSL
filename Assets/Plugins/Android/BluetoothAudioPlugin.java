package com.app.btaudio;

import android.content.Context;
import android.media.AudioDeviceCallback;
import android.media.AudioDeviceInfo;
import android.media.AudioManager;
import android.os.Build;
import android.os.Handler;
import android.os.Looper;
import android.util.Log;
import com.unity3d.player.UnityPlayer;

public class BluetoothAudioPlugin {
    private AudioManager _audioManager;
    private AudioDeviceCallback _callback;
    private String _gameObject;
    private Boolean _lastSentState;
    private String _methodName;

    public void init(Context context, String str, String str2) {
        this._gameObject = str;
        this._methodName = str2;
        try {
            this._audioManager = (AudioManager) context.getSystemService("audio");
            AudioDeviceCallback audioDeviceCallback = new AudioDeviceCallback() {
                @Override
                public void onAudioDevicesAdded(AudioDeviceInfo[] audioDeviceInfoArr) {
                    BluetoothAudioPlugin.this.sendState();
                }

                @Override
                public void onAudioDevicesRemoved(AudioDeviceInfo[] audioDeviceInfoArr) {
                    BluetoothAudioPlugin.this.sendState();
                }
            };
            this._callback = audioDeviceCallback;
            this._audioManager.registerAudioDeviceCallback(audioDeviceCallback, new Handler(Looper.getMainLooper()));
            sendState();
        } catch (Exception e) {
            Log.e("BluetoothAudioPlugin", "init failed: " + e.getMessage());
        }
    }

    public boolean isBluetoothAudioConnected() {
        AudioManager audioManager = this._audioManager;
        if (audioManager == null) {
            return false;
        }
        try {
            for (AudioDeviceInfo audioDeviceInfo : audioManager.getDevices(2)) {
                if (audioDeviceInfo != null) {
                    int type = audioDeviceInfo.getType();
                    if (type != 8 && type != 7) {
                        if (Build.VERSION.SDK_INT >= 31 && (type == 26 || type == 27)) {
                            return true;
                        }
                        if (Build.VERSION.SDK_INT >= 33 && type == 30) {
                            return true;
                        }
                    }
                    return true;
                }
            }
        } catch (Exception e) {
            Log.w("BluetoothAudioPlugin", "isBluetoothAudioConnected failed: " + e.getMessage());
        }
        return false;
    }

    
    public void sendState() {
        try {
            boolean zIsBluetoothAudioConnected = isBluetoothAudioConnected();
            Boolean bool = this._lastSentState;
            if (bool == null || bool.booleanValue() != zIsBluetoothAudioConnected) {
                this._lastSentState = Boolean.valueOf(zIsBluetoothAudioConnected);
                UnityPlayer.UnitySendMessage(this._gameObject, this._methodName, zIsBluetoothAudioConnected ? "True" : "False");
            }
        } catch (Exception e) {
            Log.w("BluetoothAudioPlugin", "sendState failed: " + e.getMessage());
        }
    }
}

package com.renotes.common;

import android.app.Activity;
import android.content.ContentResolver;
import android.content.ContentValues;
import android.content.Context;
import android.content.Intent;
import android.net.Uri;
import android.os.Build;
import android.provider.MediaStore;

import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;

/**
 * Files made for the user on Android, where an app cannot open a folder for them: copied into the shared Pictures or
 * Download folder (MediaStore, Android 10+), and handed to the system share sheet.
 */
public final class ReNotesAndroidFiles {
    private ReNotesAndroidFiles() {
    }

    /**
     * Copies a file into a shared folder such as "Download/NotesSL";
     * returns that folder + the name, or null before Android 10, where it needs a storage permission.
     */
    public static String publish(Context context, String path, String folder, String mime) throws IOException {
        Uri uri = insert(context, path, folder, mime);
        return uri == null ? null : folder + "/" + new File(path).getName();
    }

    /** Like publish, then opens the system share sheet with the published file (a picture to send to a chat, say). */
    public static String share(Activity activity, String path, String folder, String mime, String title) throws IOException {
        Uri uri = insert(activity, path, folder, mime);
        if (uri == null) return null;
        Intent send = new Intent(Intent.ACTION_SEND);
        send.setType(mime);
        send.putExtra(Intent.EXTRA_STREAM, uri);
        send.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
        Intent chooser = Intent.createChooser(send, title);
        chooser.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
        activity.startActivity(chooser);
        return folder + "/" + new File(path).getName();
    }

    /** Copies the file into the shared folder through MediaStore; null before Android 10. */
    private static Uri insert(Context context, String path, String folder, String mime) throws IOException {
        if (Build.VERSION.SDK_INT < 29) return null;
        File source = new File(path);
        ContentValues values = new ContentValues();
        values.put(MediaStore.MediaColumns.DISPLAY_NAME, source.getName());
        values.put(MediaStore.MediaColumns.MIME_TYPE, mime);
        values.put(MediaStore.MediaColumns.RELATIVE_PATH, folder);
        values.put(MediaStore.MediaColumns.IS_PENDING, 1);
        ContentResolver resolver = context.getContentResolver();
        Uri collection = mime.startsWith("image/") ? MediaStore.Images.Media.EXTERNAL_CONTENT_URI : MediaStore.Downloads.EXTERNAL_CONTENT_URI;
        Uri uri = resolver.insert(collection, values);
        if (uri == null) throw new IOException("MediaStore insert failed");
        try (InputStream in = new FileInputStream(source); OutputStream out = resolver.openOutputStream(uri)) {
            if (out == null) throw new IOException("MediaStore open failed");
            copy(in, out);
        } catch (IOException e) {
            resolver.delete(uri, null, null);
            throw e;
        }
        values.clear();
        values.put(MediaStore.MediaColumns.IS_PENDING, 0);
        resolver.update(uri, values, null, null);
        return uri;
    }

    private static void copy(InputStream in, OutputStream out) throws IOException {
        byte[] buffer = new byte[64 * 1024];
        int n;
        while ((n = in.read(buffer)) > 0) out.write(buffer, 0, n);
    }
}

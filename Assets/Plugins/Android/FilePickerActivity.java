package com.arviewer;

import android.app.Activity;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;

import java.io.File;
import java.io.FileOutputStream;
import java.io.InputStream;
import java.io.OutputStream;

/**
 * Standalone file picker activity.
 * Opens Android file picker, copies selected file to local storage,
 * then sends the LOCAL file path back to Unity via reflection.
 */
public class FilePickerActivity extends Activity {

    private static final int PICK_FILE_REQUEST = 1001;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        Intent intent = new Intent(Intent.ACTION_OPEN_DOCUMENT);
        intent.addCategory(Intent.CATEGORY_OPENABLE);
        intent.setType("*/*");
        startActivityForResult(intent, PICK_FILE_REQUEST);
    }

    @Override
    protected void onActivityResult(int requestCode, int resultCode, Intent data) {
        super.onActivityResult(requestCode, resultCode, data);

        if (requestCode == PICK_FILE_REQUEST) {
            if (resultCode == RESULT_OK && data != null && data.getData() != null) {
                Uri uri = data.getData();
                String localPath = copyUriToLocal(uri);

                if (localPath != null) {
                    sendToUnity(localPath);
                } else {
                    sendToUnity("ERROR:Failed to copy file");
                }
            } else {
                sendToUnity("");
            }
        }

        finish();
    }

    /**
     * Copy content URI to a local file in the app's files directory.
     * Returns the absolute path to the local copy, or null on failure.
     */
    private String copyUriToLocal(Uri uri) {
        try {
            File destFile = new File(getFilesDir(), "picked_model.glb");
            InputStream inputStream = getContentResolver().openInputStream(uri);

            if (inputStream == null) return null;

            OutputStream outputStream = new FileOutputStream(destFile);
            byte[] buffer = new byte[16384];
            int bytesRead;
            long totalBytes = 0;

            while ((bytesRead = inputStream.read(buffer)) != -1) {
                outputStream.write(buffer, 0, bytesRead);
                totalBytes += bytesRead;
            }

            outputStream.flush();
            outputStream.close();
            inputStream.close();

            android.util.Log.d("FilePickerActivity",
                    "File copied: " + totalBytes + " bytes -> " + destFile.getAbsolutePath());

            return destFile.getAbsolutePath();
        } catch (Exception e) {
            android.util.Log.e("FilePickerActivity", "Copy failed: " + e.getMessage());
            e.printStackTrace();
            return null;
        }
    }

    /**
     * Send result to Unity via reflection (avoids compile-time dependency).
     */
    private void sendToUnity(String message) {
        try {
            Class<?> unityPlayer = Class.forName("com.unity3d.player.UnityPlayer");
            java.lang.reflect.Method sendMessage = unityPlayer.getMethod(
                    "UnitySendMessage", String.class, String.class, String.class);
            sendMessage.invoke(null, "AppManager", "OnFilePickerResult", message);

            android.util.Log.d("FilePickerActivity", "Sent to Unity: " + message);
        } catch (Exception e) {
            android.util.Log.e("FilePickerActivity", "UnitySendMessage failed: " + e.getMessage());
            e.printStackTrace();
        }
    }
}

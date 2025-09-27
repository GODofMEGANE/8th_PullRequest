using UnityEngine;

public static class DataManager {
    private static float startTime;

    public static void ResetTimer() {
        startTime = Time.time;
    }
    public static float GetTimer() {
        return Time.time - startTime;
    }

    public static int correctCount = 0;
    public static int incorrectCount = 0;
}
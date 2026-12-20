package aether.ui.token;

/** Light or dark appearance, independent from the colour palette. */
public enum ThemeMode {
    LIGHT("light"),
    DARK("dark");

    private final String key;

    ThemeMode(String key) {
        this.key = key;
    }

    public String key() {
        return key;
    }

    public static ThemeMode fromKey(String key) {
        for (ThemeMode mode : values()) {
            if (mode.key.equalsIgnoreCase(key)) {
                return mode;
            }
        }
        return LIGHT;
    }
}

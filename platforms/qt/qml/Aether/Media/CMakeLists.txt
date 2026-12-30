qt_add_qml_module(AetherMedia
    STATIC
    URI Aether.Media
    CLASS_NAME AetherMediaPlugin
    NO_IMPORT_SCAN
    QML_FILES AetherMediaPlayer.qml AetherVideoPlayer.qml
)
target_link_libraries(AetherMedia PUBLIC AetherUIplugin Qt6::Quick Qt6::QuickControls2)

qt_add_qml_module(AetherGallery
    STATIC
    CLASS_NAME AetherGalleryPlugin
    URI Aether.Gallery
    NO_IMPORT_SCAN
    SOURCES projectmodel.h
    QML_FILES
        Main.qml Session.qml Overview.qml FormPage.qml Materials.qml MotionPage.qml
        SelectionPage.qml FeedbackPage.qml
        DataPage.qml DesktopPage.qml UtilityPage.qml SchedulePage.qml
        DashboardPage.qml ChartsPage.qml MediaPage.qml
        Terrace.qml Section.qml
)
target_link_libraries(AetherGallery PUBLIC AetherUIplugin AetherMediaplugin Qt6::QuickControls2)
set(brand "${PROJECT_SOURCE_DIR}/../../showcase/gallery/mark.svg")
set_source_files_properties("${brand}" PROPERTIES QT_RESOURCE_ALIAS mark.svg)
qt_add_resources(AetherGallery gallery_brand PREFIX "/gallery" FILES "${brand}")

set(demo_media "${PROJECT_SOURCE_DIR}/../../showcase/examples/media")
qt_add_resources(AetherGallery gallery_media PREFIX "/gallery" BASE "${demo_media}"
    FILES "${demo_media}/aether-demo.mp4" "${demo_media}/aether-demo-poster.svg")

qt_add_executable(aether-gallery main.cpp)
set_property(TARGET aether-gallery PROPERTY QT_QML_MODULE_NO_IMPORT_SCAN TRUE)
target_link_libraries(aether-gallery PRIVATE AetherGalleryplugin Qt6::Quick Qt6::QuickControls2)

find_package(Qt6 6.5 REQUIRED COMPONENTS Test)
qt_add_executable(aether-qt-tests tst_gallery.cpp)
set_property(TARGET aether-qt-tests PROPERTY QT_QML_MODULE_NO_IMPORT_SCAN TRUE)
target_link_libraries(aether-qt-tests PRIVATE AetherGalleryplugin Qt6::Quick Qt6::QuickControls2 Qt6::Test)
foreach(scale IN ITEMS 1 1.5)
    add_test(NAME gallery-${scale} COMMAND aether-qt-tests)
    set_tests_properties(gallery-${scale} PROPERTIES
        ENVIRONMENT "QT_QPA_PLATFORM=offscreen;QT_QUICK_BACKEND=software;QT_SCALE_FACTOR=${scale};QML_DISABLE_DISK_CACHE=1"
        TIMEOUT 90)
endforeach()

qt_add_executable(aether-qt-capture EXCLUDE_FROM_ALL capture.cpp)
set_property(TARGET aether-qt-capture PROPERTY QT_QML_MODULE_NO_IMPORT_SCAN TRUE)
target_link_libraries(aether-qt-capture PRIVATE AetherGalleryplugin Qt6::Quick Qt6::QuickControls2 Qt6::Test)

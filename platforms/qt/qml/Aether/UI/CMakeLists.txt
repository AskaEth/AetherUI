set_source_files_properties(ChoiceMark.qml ChoiceLabel.qml SearchInput.qml PROPERTIES QT_QML_INTERNAL_TYPE TRUE)
set_source_files_properties(AetherTheme.qml PROPERTIES QT_QML_SINGLETON_TYPE TRUE)
qt_add_qml_module(AetherUI
    STATIC
    URI Aether.UI
    CLASS_NAME AetherUIPlugin
    SOURCES tokens.h tokens.cpp platform.h platform.cpp
    QML_FILES
        AetherTheme.qml
        AetherWindow.qml AetherSurface.qml AetherCard.qml
        AetherFocus.qml AetherIcon.qml AetherToolTip.qml
        AetherButton.qml AetherSwitch.qml AetherTextField.qml AetherSlider.qml AetherProgressBar.qml
        ChoiceMark.qml ChoiceLabel.qml AetherCheckBox.qml AetherRadioButton.qml
        AetherSelect.qml AetherInputNumber.qml AetherTextArea.qml
        AetherBadge.qml AetherAlert.qml AetherToast.qml
        AetherDialog.qml AetherConfirmDialog.qml AetherDrawer.qml AetherPopover.qml
        AetherScrollBar.qml AetherListItem.qml AetherList.qml AetherTable.qml AetherPagination.qml
        AetherSpinner.qml AetherSkeleton.qml AetherEmptyState.qml AetherErrorState.qml
        AetherMenu.qml AetherMenuItem.qml AetherMenuBar.qml AetherContextMenu.qml
        AetherTreeView.qml AetherSplitView.qml AetherToolBar.qml AetherStatusBar.qml
        AetherBreadcrumb.qml AetherAccordion.qml AetherKeySequenceEdit.qml AetherColorPicker.qml
        AetherCommandPalette.qml AetherDropZone.qml
        SearchInput.qml AetherComboBox.qml AetherMultiSelect.qml AetherDatePicker.qml AetherTimePicker.qml
        AetherFormField.qml AetherActionGroup.qml AetherSwitchGroup.qml AetherPathListEditor.qml
        AetherTopBar.qml AetherBottomBar.qml AetherDetailHeader.qml AetherContentPanel.qml
        AetherSummary.qml AetherStatCard.qml AetherMotion.qml
        AetherChart.qml AetherSparkline.qml AetherCodeCard.qml
        AetherTabs.qml AetherSidebar.qml AetherView.qml
)
target_link_libraries(AetherUI PUBLIC Qt6::Quick Qt6::QuickControls2)
target_include_directories(AetherUI PRIVATE "${CMAKE_CURRENT_SOURCE_DIR}")

# Embed the canonical file, so applications never need a checkout at runtime.
set(foundation "${PROJECT_SOURCE_DIR}/../../foundations")
qt_add_resources(AetherUI aether_design
    PREFIX "/aether" BASE "${foundation}" FILES "${foundation}/tokens.json")

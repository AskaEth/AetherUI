// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Vertical list container whose own shell follows ContainerMode (OFF by default: no
    /// background/wash while padding and item layout stay intact). Items keep their own
    /// selected/hover surface; selection is single-index and fires SelectionChanged.
    /// </summary>
    public sealed class AetherList : AetherElement
    {
        public const int ListPadding = 8;
        public const int ItemGap = 4;

        private readonly List<AetherListItem> _items = new List<AetherListItem>();
        private int _selectedIndex = -1;

        public AetherList(AetherTheme theme = null)
            : base(theme)
        {
            focusable = false;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            RefreshStyle();
        }

        public event Action<int, AetherListItem> SelectionChanged;

        public IReadOnlyList<AetherListItem> Items
        {
            get { return _items; }
        }

        public int ItemCount
        {
            get { return _items.Count; }
        }

        public int SelectedIndex
        {
            get { return _selectedIndex; }
        }

        public AetherListItem SelectedItem
        {
            get
            {
                if (_selectedIndex >= 0 && _selectedIndex < _items.Count)
                {
                    return _items[_selectedIndex];
                }
                return null;
            }
        }

        public bool ContainerSurfaceVisible
        {
            get { return ContainerShellEnabled && SurfaceShellVisible; }
        }

        public int ContentPadding
        {
            get { return ListPadding; }
        }

        public int EffectiveRadiusPx { get; private set; }
        public Color ContentBackgroundColor { get; private set; }

        public AetherListItem ItemAt(int index)
        {
            return index >= 0 && index < _items.Count ? _items[index] : null;
        }

        public AetherListItem AddItem(string text, string secondaryText = null, bool disabled = false)
        {
            AetherListItem item = new AetherListItem(text, secondaryText, Theme);
            if (disabled)
            {
                item.SetEnabled(false);
            }
            AddItem(item);
            return item;
        }

        public void AddItem(AetherListItem item)
        {
            if (item == null || _items.Contains(item))
            {
                return;
            }
            item.SetTheme(Theme);
            item.Activated += HandleItemActivated;
            _items.Add(item);
            Add(item);
            RefreshStyle();
        }

        public bool RemoveItem(AetherListItem item)
        {
            int index = _items.IndexOf(item);
            if (index < 0)
            {
                return false;
            }
            item.Activated -= HandleItemActivated;
            Remove(item);
            _items.RemoveAt(index);
            if (_selectedIndex == index)
            {
                _selectedIndex = -1;
            }
            else if (_selectedIndex > index)
            {
                _selectedIndex--;
            }
            RefreshStyle();
            return true;
        }

        public void Select(int index)
        {
            Select(index, true);
        }

        public void Select(int index, bool notify)
        {
            if (index < -1 || index >= _items.Count)
            {
                return;
            }
            bool changed = _selectedIndex != index;
            _selectedIndex = index;
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].SetSelected(i == index);
            }
            UpdateAccessible();
            if (changed && notify && SelectionChanged != null)
            {
                SelectionChanged(_selectedIndex, SelectedItem);
            }
        }

        public void ClearSelection()
        {
            Select(-1, true);
        }

        public override void SetTheme(AetherTheme theme)
        {
            base.SetTheme(theme);
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].SetTheme(Theme);
            }
        }

        protected override void ClearInteractionState()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].SetHovered(false);
                _items[i].SetPressed(false);
            }
        }

        private void HandleItemActivated(AetherListItem item)
        {
            int index = _items.IndexOf(item);
            if (index >= 0)
            {
                Select(index, true);
            }
        }

        private void UpdateAccessible()
        {
            if (string.IsNullOrEmpty(AccessibleName))
            {
                AccessibleName = "List";
            }
            if (_selectedIndex >= 0 && _selectedIndex < _items.Count)
            {
                AccessibleDescription = "Selected: " + _items[_selectedIndex].Text;
            }
            else
            {
                AccessibleDescription = string.Empty;
            }
        }

        protected override void OnRefreshStyle()
        {
            UpdateAccessible();
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.paddingTop = ListPadding;
            style.paddingBottom = ListPadding;
            style.paddingLeft = ListPadding;
            style.paddingRight = ListPadding;

            AetherSurfaceApplication application = SurfaceApplication;
            int radius = ResolveRadius(AetherRadiusShape.Panel);
            EffectiveRadiusPx = radius;
            bool visible = ContainerShellEnabled;
            ApplySurfaceVisual(
                application.FillColor,
                radius,
                visible,
                ResolveColor(AetherColorRole.Mist),
                ResolveColor(AetherColorRole.Peach),
                true);
            ContentBackgroundColor = visible ? application.FillColor : Color.clear;

            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].style.marginBottom = i < _items.Count - 1 ? ItemGap : 0;
            }
        }
    }
}

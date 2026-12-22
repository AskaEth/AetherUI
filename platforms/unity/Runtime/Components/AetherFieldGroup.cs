// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Lightweight layout group for checkbox, radio and switch controls, mirroring Web
    /// .ae-field-group with data-ae-orientation. Horizontal (wrapping) is the default;
    /// vertical stacks fields in a left-aligned column with tokens.spacing[1] gaps.
    /// Draws no surface, border or shadow. Radios that need mutual exclusion still join
    /// an AetherRadioGroup.
    /// </summary>
    public sealed class AetherFieldGroup : VisualElement
    {
        public const int DefaultGap = 8;

        private readonly List<VisualElement> _fields = new List<VisualElement>();
        private AetherOrientation _orientation;
        private int _gap = DefaultGap;
        private string _accessibleName = "Field group";
        private string _accessibleDescription = "horizontal";

        public AetherFieldGroup()
            : this(AetherOrientation.Horizontal)
        {
        }

        public AetherFieldGroup(AetherOrientation orientation)
        {
            pickingMode = PickingMode.Ignore;
            _orientation = orientation == AetherOrientation.Vertical
                ? AetherOrientation.Vertical
                : AetherOrientation.Horizontal;
            style.flexShrink = 0;
            ApplyLayout();
        }

        public AetherOrientation Orientation
        {
            get { return _orientation; }
            set
            {
                AetherOrientation next = value == AetherOrientation.Vertical
                    ? AetherOrientation.Vertical
                    : AetherOrientation.Horizontal;
                if (_orientation == next)
                {
                    return;
                }
                _orientation = next;
                ApplyLayout();
            }
        }

        public void SetOrientation(AetherOrientation orientation)
        {
            Orientation = orientation;
        }

        public void SetOrientationKey(string key)
        {
            Orientation = AetherOrientations.FromKey(key);
        }

        public int Gap
        {
            get { return _gap; }
            set
            {
                _gap = value < 0 ? 0 : value;
                ApplyLayout();
            }
        }

        public string AccessibleName
        {
            get { return _accessibleName; }
            set { _accessibleName = value ?? string.Empty; }
        }

        public string AccessibleDescription
        {
            get { return _accessibleDescription; }
            set { _accessibleDescription = value ?? string.Empty; }
        }

        public IReadOnlyList<VisualElement> Fields
        {
            get { return _fields; }
        }

        public int AddField(VisualElement field)
        {
            if (field == null)
            {
                return -1;
            }
            int existing = _fields.IndexOf(field);
            if (existing >= 0)
            {
                return existing;
            }
            _fields.Add(field);
            Add(field);
            ApplyLayout();
            return _fields.Count - 1;
        }

        public void RemoveField(VisualElement field)
        {
            if (field == null || !_fields.Remove(field))
            {
                return;
            }
            field.RemoveFromHierarchy();
            ApplyLayout();
        }

        private void ApplyLayout()
        {
            bool vertical = _orientation == AetherOrientation.Vertical;
            style.flexDirection = vertical ? FlexDirection.Column : FlexDirection.Row;
            style.flexWrap = vertical ? Wrap.NoWrap : Wrap.Wrap;
            style.alignItems = vertical ? Align.FlexStart : Align.Center;
            _accessibleDescription = _orientation.Key();
            for (int i = 0; i < _fields.Count; i++)
            {
                VisualElement field = _fields[i];
                if (field == null)
                {
                    continue;
                }
                AetherStyle.SetBorderless(field);
                bool hasNext = i < _fields.Count - 1;
                if (vertical)
                {
                    field.style.marginRight = 0;
                    field.style.marginBottom = hasNext ? _gap : 0;
                    field.style.alignSelf = Align.FlexStart;
                }
                else
                {
                    field.style.marginBottom = 0;
                    field.style.marginRight = hasNext ? _gap : 0;
                }
            }
        }
    }
}

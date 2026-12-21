// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Multi-line text area wrapping Unity's multiline TextField with the Aether frosted
    /// frame. Unlike the single-line pill input, the default radius uses the control bucket
    /// (12 / 6 / 0). Invalid input switches the inside focus highlight to danger.
    /// </summary>
    public sealed class AetherTextArea : AetherTextInputBase
    {
        public const int DefaultRows = 3;
        private int _rows = DefaultRows;

        public AetherTextArea(AetherTheme theme = null)
            : this(string.Empty, theme)
        {
        }

        public AetherTextArea(string placeholder, AetherTheme theme = null)
            : base(theme, true)
        {
            Placeholder = placeholder;
        }

        public int Rows
        {
            get { return _rows; }
            set
            {
                _rows = Mathf.Max(1, value);
                RefreshStyle();
            }
        }

        protected override int InputHeight
        {
            get
            {
                AetherTypographySpec spec = ResolveTypography(AetherTypographyRole.Control);
                return Mathf.Max(ControlHeight, spec.LineHeight * _rows + Space(1) * 2);
            }
        }

        protected override int EffectiveInputRadius()
        {
            return ResolveRadius(AetherRadiusShape.Control);
        }

        protected override Vector2 RootPadding()
        {
            return new Vector2(Space(2), Space(1));
        }
    }
}

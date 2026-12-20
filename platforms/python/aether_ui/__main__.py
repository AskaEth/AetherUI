# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Allow `python3 -m aether_ui` as an alias for `python3 -m aether_ui.showcase`."""

from .showcase import main

if __name__ == "__main__":
    raise SystemExit(main())

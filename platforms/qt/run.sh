#!/bin/sh
# Aether UI · Qt
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0
set -eu
source_dir=$(CDPATH='' cd -- "$(dirname -- "$0")" && pwd)
work="${AETHER_QT_WORK:-$source_dir/../../.tmp/aether-qt}"
export TMPDIR="$work/scratch"
export TMP="$TMPDIR" TEMP="$TMPDIR"
export XDG_CACHE_HOME="$work/cache"
mkdir -p "$TMPDIR" "$XDG_CACHE_HOME"

test_mode=OFF
if [ "${1:-}" = "--test" ]; then
    test_mode=ON
fi

cmake -S "$source_dir" -B "$work/build" -DCMAKE_BUILD_TYPE=Release \
    -DBUILD_TESTING="$test_mode" -DAETHER_BUILD_GALLERY=ON
cmake --build "$work/build" --parallel "${CMAKE_BUILD_PARALLEL_LEVEL:-2}"
if [ "$test_mode" = ON ]; then
    exec ctest --test-dir "$work/build" --output-on-failure
fi
exec "$work/build/gallery/aether-gallery" "$@"

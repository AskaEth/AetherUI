#!/usr/bin/env bash
# Aether UI · Unity 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0
#
# Syncs the Unity UPM package and Editor tests to a temporary directory on the
# remote Windows host (default: ml), runs Tuanjie/Unity in batchmode on the
# package's Editor test runner, prints the PASSED/FAILED summary, and always
# removes the remote temporary directory.
#
# Environment overrides:
#   AETHER_UNITY_HOST           ssh host (default: ml)
#   AETHER_TUANJIE_WIN          Tuanjie.exe path on host (default: D:\TuanjieEditor\Tuanjie.exe)
#   AETHER_UNITY_REMOTE_BASE    remote temp base (default: D:\tmp)
#   AETHER_UNITY_RUN_ID         run id suffix (default: timestamp + pid)
#   AETHER_UNITY_KEEP_LOG       path to keep the Unity log locally (optional)
#   AETHER_UNITY_VERSION        ProjectVersion m_EditorVersion (default: 2022.3.62t20)
#   AETHER_UNITY_REVISION       ProjectVersion revision (default: cb1d03ff0a43)
#   AETHER_UNITY_METHOD         Editor ExecuteMethod (default: Aether.UI.Tests.AetherAllTestRunner.Run,
#                               which runs all 11 suites: Core, Components, Overlays, Layout,
#                               Loading, Data, Content, Path, Media, Motion and ViewTransition)

set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
UNITY_ROOT="$(cd "${SCRIPT_DIR}/.." && pwd)"
REPO_ROOT="$(cd "${UNITY_ROOT}/../.." && pwd)"

HOST="${AETHER_UNITY_HOST:-ml}"
TUANJIE_WIN="${AETHER_TUANJIE_WIN:-D:\\TuanjieEditor\\Tuanjie.exe}"
TUANJIE_POSIX="${TUANJIE_WIN//\\//}"
REMOTE_BASE_WIN="${AETHER_UNITY_REMOTE_BASE:-D:\\tmp}"
REMOTE_BASE_POSIX="${REMOTE_BASE_WIN//\\//}"
RUN_ID="${AETHER_UNITY_RUN_ID:-$(date +%Y%m%d-%H%M%S)-$$}"
REMOTE_DIR_WIN="${REMOTE_BASE_WIN}\\aether-unity-${RUN_ID}"
REMOTE_DIR_POSIX="${REMOTE_BASE_POSIX}/aether-unity-${RUN_ID}"
UNITY_VERSION="${AETHER_UNITY_VERSION:-2022.3.62t20}"
UNITY_REVISION="${AETHER_UNITY_REVISION:-cb1d03ff0a43}"
METHOD="${AETHER_UNITY_METHOD:-Aether.UI.Tests.AetherAllTestRunner.Run}"

LOCAL_WORK="${TMPDIR:-${REPO_ROOT}/.tmp}"
mkdir -p "${LOCAL_WORK}"
LOCAL_STAGE="$(mktemp -d "${LOCAL_WORK}/aether-unity-stage-${RUN_ID}.XXXXXX")"
LOCAL_LOG="${LOCAL_STAGE}/unity.log"
REMOTE_CREATED=0

cleanup() {
    local status=$?
    if [ "${REMOTE_CREATED}" = "1" ]; then
        ssh -o ConnectTimeout=20 "${HOST}" \
            "powershell -NoProfile -ExecutionPolicy Bypass -Command \"if (Test-Path -LiteralPath '${REMOTE_DIR_POSIX}') { Remove-Item -LiteralPath '${REMOTE_DIR_POSIX}' -Recurse -Force -ErrorAction SilentlyContinue }\"" \
            >/dev/null 2>&1 || true
    fi
    rm -rf "${LOCAL_STAGE}"
    exit "${status}"
}
trap cleanup EXIT

if [ ! -f "${UNITY_ROOT}/package.json" ]; then
    echo "verify-unity: package.json not found under ${UNITY_ROOT}" >&2
    exit 2
fi
if [ ! -f "${REPO_ROOT}/foundations/tokens.json" ]; then
    echo "verify-unity: foundations/tokens.json not found under ${REPO_ROOT}" >&2
    exit 2
fi

echo "verify-unity: staging project in ${LOCAL_STAGE}"
PROJECT_STAGE="${LOCAL_STAGE}/project"
PACKAGE_STAGE="${PROJECT_STAGE}/Packages/com.askaeth.aether-ui"
mkdir -p "${PROJECT_STAGE}/Assets/AetherUITestData" \
    "${PROJECT_STAGE}/Packages" \
    "${PROJECT_STAGE}/ProjectSettings" \
    "${PACKAGE_STAGE}"

cp "${REPO_ROOT}/foundations/tokens.json" "${PROJECT_STAGE}/Assets/AetherUITestData/tokens.json"
cp "${UNITY_ROOT}/package.json" "${PACKAGE_STAGE}/package.json"
cp -R "${UNITY_ROOT}/Runtime" "${PACKAGE_STAGE}/Runtime"
cp -R "${UNITY_ROOT}/Tests" "${PACKAGE_STAGE}/Tests"
cp "${SCRIPT_DIR}/run-verify.ps1" "${LOCAL_STAGE}/run-verify.ps1"

cat > "${PROJECT_STAGE}/Packages/manifest.json" <<'JSON'
{
  "dependencies": {
    "com.unity.modules.uielements": "1.0.0"
  }
}
JSON

cat > "${PROJECT_STAGE}/ProjectSettings/ProjectVersion.txt" <<EOF
m_EditorVersion: ${UNITY_VERSION}
m_EditorVersionWithRevision: ${UNITY_VERSION} (${UNITY_REVISION})
EOF

echo "verify-unity: creating remote temp dir ${REMOTE_DIR_WIN} on ${HOST}"
ssh -o ConnectTimeout=20 "${HOST}" \
    "powershell -NoProfile -ExecutionPolicy Bypass -Command \"New-Item -ItemType Directory -Force -Path '${REMOTE_DIR_POSIX}' | Out-Null\"" \
    >/dev/null
REMOTE_CREATED=1

echo "verify-unity: copying staged project via scp"
scp -q -r "${LOCAL_STAGE}/." "${HOST}:${REMOTE_DIR_POSIX}/"

echo "verify-unity: running Tuanjie batchmode tests on ${HOST}"
set +e
ssh -o ConnectTimeout=20 "${HOST}" \
    "powershell -NoProfile -ExecutionPolicy Bypass -File '${REMOTE_DIR_POSIX}/run-verify.ps1' -ProjectPath '${REMOTE_DIR_POSIX}/project' -LogPath '${REMOTE_DIR_POSIX}/unity.log' -Tuanjie '${TUANJIE_POSIX}' -Method '${METHOD}'"
REMOTE_STATUS=$?
set -e

SCP_COPY_STATUS=0
scp -q "${HOST}:${REMOTE_DIR_POSIX}/unity.log" "${LOCAL_LOG}" || SCP_COPY_STATUS=$?

if [ -f "${LOCAL_LOG}" ]; then
    if [ -n "${AETHER_UNITY_KEEP_LOG:-}" ]; then
        cp "${LOCAL_LOG}" "${AETHER_UNITY_KEEP_LOG}"
        echo "verify-unity: saved log to ${AETHER_UNITY_KEEP_LOG}"
    fi
    if grep -qE 'PASSED \([0-9]+ checks\)' "${LOCAL_LOG}" && ! grep -q 'FAILED (' "${LOCAL_LOG}"; then
        grep -oE 'PASSED \([0-9]+ checks\)' "${LOCAL_LOG}" | sed 's/^/verify-unity: /'
    else
        echo "verify-unity: test run failed; relevant log lines:" >&2
        grep -E 'FAIL:|FAILED \(|error CS|Exception|Aborting batchmode|Scripts have compiler errors' "${LOCAL_LOG}" | tail -n 80 >&2 || true
    fi
elif [ "${SCP_COPY_STATUS}" -ne 0 ]; then
    echo "verify-unity: could not copy remote log" >&2
fi

if [ "${REMOTE_STATUS}" -ne 0 ] || [ "${SCP_COPY_STATUS}" -ne 0 ]; then
    exit 1
fi
if [ -f "${LOCAL_LOG}" ] && (! grep -qE 'PASSED \([0-9]+ checks\)' "${LOCAL_LOG}" || grep -q 'FAILED (' "${LOCAL_LOG}"); then
    exit 1
fi
exit 0

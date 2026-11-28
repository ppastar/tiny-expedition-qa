#!/usr/bin/env bash
# Android 개발 빌드(APK) · 실기기 설치 · 자동 플레이.
# 사용:
#   UNITY=<Unity.exe> scripts/android.sh build         # UnityProject/Build/Android/TinyExpedition.apk
#   ADB_SERIAL=<serial> scripts/android.sh install     # adb install -r 후 실행
#   ADB_SERIAL=<serial> scripts/android.sh autoplay    # 자동 플레이 → artifacts/android-autoplay/ 로 스크린샷·로그 회수
# 필요: Unity 6000.5.6f1 + Android Build Support(SDK·NDK·OpenJDK), adb, 개발자 옵션·USB(무선) 디버깅이 켜진 기기
set -euo pipefail
cd "$(dirname "$0")/.."

PKG=com.ppastar.tinyexpedition
ACT=com.unity3d.player.UnityPlayerGameActivity
APK=UnityProject/Build/Android/TinyExpedition.apk
ADB=(adb)
[ -n "${ADB_SERIAL:-}" ] && ADB=(adb -s "$ADB_SERIAL")

case "${1:-}" in
  build)
    : "${UNITY:?UNITY 환경변수에 Unity 실행 파일 경로를 넣으세요}"
    mkdir -p artifacts
    "$UNITY" -batchmode -buildTarget Android -projectPath UnityProject \
      -executeMethod TinyExpedition.EditorTools.QaEditorTools.BuildAndroid -logFile artifacts/unity-android.log || true
    grep -E "\[QA-BUILD\]|error CS" artifacts/unity-android.log || true
    [ -f "$APK" ] || { echo "빌드 실패 — artifacts/unity-android.log 확인"; exit 1; }
    ;;
  install)
    "${ADB[@]}" install -r "$APK"
    "${ADB[@]}" shell am start -n "$PKG/$ACT"
    ;;
  autoplay)
    # 실제 세이브는 건드리지 않는다(자동 플레이는 결과 폴더 안에 따로 세이브).
    out=artifacts/android-autoplay
    rm -rf "$out"; mkdir -p "$out"
    "${ADB[@]}" shell am force-stop "$PKG"
    "${ADB[@]}" logcat -c
    "${ADB[@]}" shell am start -n "$PKG/$ACT" --es qaAutoplay autoplay
    # 앱이 끝날 때까지 기다린다(최대 5분). 판정은 logcat의 마지막 [QA-AUTOPLAY] 줄.
    for _ in $(seq 1 150); do
      sleep 2
      "${ADB[@]}" logcat -d -s Unity:I | grep -q "\[QA-AUTOPLAY\] \(완료\|중단됨\)" && break
    done
    "${ADB[@]}" logcat -d -s Unity:I | grep -E "\[QA-(AUTOPLAY|SCREEN)\]" > "$out/autoplay.log" || true
    "${ADB[@]}" pull "/sdcard/Android/data/$PKG/files/autoplay/." "$out/" > /dev/null
    cat "$out/autoplay.log"
    grep -q "\[QA-AUTOPLAY\] 완료 (모든 단계 통과)" "$out/autoplay.log"
    ;;
  *)
    echo "사용: scripts/android.sh build|install|autoplay"; exit 2 ;;
esac

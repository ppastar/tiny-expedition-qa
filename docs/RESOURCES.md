---
updated: 2026-11-29
gcp: { used: false, projects: [], billing_account: "" }
oracle: { used: false, resources: [] }
vercel: { used: false, projects: [] }
supabase: { used: false, projects: [] }
cloudflare: { used: false, items: [] }
llm: { used: false, providers: [] }
other_paid: []
monthly_cost_krw: { estimate: 0, note: "공개 레포의 GitHub Actions 기본 러너만 사용(무료)" }
cost_guard: "none (유료 자원 없음)"
---

# 자원 · 비용

이 저장소가 쓰는 외부 자원은 **GitHub(저장소 · Actions)** 뿐입니다. 게임은 오프라인이라 서버 · DB · 결제 · LLM 호출이 없습니다.

## GitHub Actions

| 항목 | 내용 |
|---|---|
| 위치 | 공개 저장소 `ppastar/tiny-expedition-qa` |
| 무엇 | [`qa.yml`](../.github/workflows/qa.yml). `core` job은 `main` push · PR · 수동 실행, `mutation` job은 PR · 수동 실행에서 돈다 |
| 러너 | GitHub 호스팅 `ubuntu-latest` (자체 호스팅 러너 0대) |
| 저장 | 결과물 `qa-report`, 보관 90일. 2026-11-29 확인: 27개 · 약 0.45MB, Actions 캐시 0 |
| 월 비용 | ₩0 (공개 저장소의 기본 러너는 무료) |
| 비용 막는 장치 | 따로 없음. 저장소를 비공개로 바꾸거나 더 큰 러너를 쓰면 과금 조건이 달라지므로 그때 다시 확인 |
| 끄거나 줄이기 | `qa.yml`의 트리거를 줄이거나 저장소 Settings › Actions에서 끈다. 저장 용량은 `upload-artifact`의 `retention-days`로 줄인다 |
| 비밀값 | 없음 (저장소 시크릿 · 변수 0개, 1Password 항목 없음) |

## 로컬에서만 쓰는 것 (클라우드 비용 없음)

- **Unity 6000.5.6f1**: EditMode · PlayMode 테스트와 빌드는 개발 PC에서만 돌립니다. 스크립트가 요구하는 라이선스는 Personal(무료) 이상이며, 실제 활성화된 라이선스 등급은 확인 못 함. 프로젝트 설정에서 Unity Cloud · Analytics · Ads · Purchasing은 꺼져 있습니다.
- **패키지**: NuGet, Unity 패키지, `art/`의 pnpm 패키지(`@resvg/resvg-js`)는 모두 공개 레지스트리에서 받습니다.

## 쓰지 않는 것

| 자원 | 확인한 방법 (2026-11-29) |
|---|---|
| GCP · Vercel | 코드 · 설정에 참조 없음. CLI 프로젝트 목록에 이 저장소 이름의 프로젝트 없음 |
| Oracle · Supabase · Cloudflare · 도메인 · Google Play | 코드 · 설정에 참조 없음 (계정 쪽은 따로 조회하지 않음) |
| GitHub Pages · Releases · Environments · Webhooks · Deployments | GitHub API로 확인, 모두 없음 |
| LLM | 게임 · 도구 · CI에 LLM 호출이나 API 키 없음. 개발에 쓴 Claude Code는 개인 개발 도구라 이 저장소의 자원 · 비용으로 세지 않음 |

Unity 테스트를 CI로 옮기는 등([테스트 계획](TEST_PLAN.md)의 CI 확장) 자원 · 시크릿 · 외부 서비스가 늘면 이 문서를 같은 PR에서 고칩니다.

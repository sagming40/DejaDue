# 0007. 명령은 C# 파일 스크립트 하나로, CI는 GitHub Actions, 배포는 사람이 시작한다

- 상태: 채택
- 날짜: 2026-12-01

## 맥락
서버(C#, [0002](0002-server-aspnet-core.md))와 프론트(Angular, [0003](0003-frontend-angular.md))가 따로 돌고, DB는 Docker, 기기는 셋(노트북 · 집 PC · 회사 PC)이다. 자주 치는 명령(DB 띄우기 · 개발 서버 · 테스트 · API 클라이언트 생성 · 배포)을 한 이름으로 묶고, push마다 검사하는 CI와 운영 배포 방식이 필요하다.

사용자는 just(pc-buildcheck) · Task(cbt-journal · PlayLedger) · Babashka · Mix(Itinerail)를 써 봐서 이번에는 뺐다(2026-12-01).

## 결정
**명령 묶기 — C# 파일 스크립트 하나** (사용자 확정 2026-12-01)
- `scripts/*.cs`를 프로젝트 파일 없이 `dotnet scripts/이름.cs`로 실행한다. .NET SDK 10.0.100부터 되는 공식 기능("File-based apps", learn.microsoft.com, 2026-12-01 확인). 스크립트 맨 위 `#:package` 등 지시어로 의존성을 적는다.
- 프론트 명령은 Angular 기본 `npm` 스크립트(`npm start` · `npm test` · `npm run build`)에 둔다.
- 버전 고정은 생태계 기본 기능으로: .NET SDK는 루트 `global.json`, Node는 `package.json`의 `engines` · `.nvmrc`. 세부는 M2에서 공식 문서로 다시 본다.
- 공식 문서 주의: 같은 파일 스크립트를 동시에 여러 번 돌리면 빌드 출력이 충돌할 수 있다 — 동시에 띄울 것(서버 + 프론트)은 스크립트 하나가 자식 프로세스로 띄운다 *(판단, M2에서 확정)*.

**CI — GitHub Actions, PlayLedger `ci.yml` 구조** (사용자 확정 2026-12-01)

| job | 하는 일 |
|---|---|
| `api` | `actions/setup-dotnet`(v6.1.0) → `dotnet test`(Testcontainers가 PostgreSQL을 띄운다) → EF 모델과 마이그레이션이 어긋나지 않았는지 검사 |
| `web` | `actions/setup-node`(v7.1.0) → `npm ci` → lint · Vitest · `ng build` |
| `contract` | OpenAPI 문서로 Orval을 다시 돌려, 생성된 클라이언트가 커밋된 것과 다르면 실패 *(PlayLedger에 없던 칸)* |
| `audit` | 알려진 취약점(`dotnet list package --vulnerable` · `npm audit`), 테스트와 따로 |
| `images` | 위 job이 다 통과한 **main push**만, **GHCR**에 커밋 SHA 태그로. ASP.NET Core가 SPA까지 내보내므로 이미지 하나 |

액션 버전은 2026-12-01 GitHub 릴리스: checkout v7.0.1 · setup-dotnet v6.1.0 · setup-node v7.1.0 · docker/build-push-action v7.4.0.

**CD — 사람이 명령으로 시작** (PlayLedger `scripts/deploy.ps1` 확인 단계를 C# 스크립트로)
- 커밋 안 된 변경 없음 → 지금 커밋 = origin/main → 그 커밋의 CI 성공을 GitHub API로 확인 → SSH로 서버 배포 스크립트 한 번 → 밖에서 헬스 확인. 미리보기 모드는 서버에 가지 않는다.
- 서버 SSH 키는 GitHub에 맡기지 않는다. 서버(Vultr · AWS)는 M5에서 정한다 — 이 구조는 서버가 바뀌어도 같다.

## 검토한 대안
- **mise**(v2026.12.0): 도구 버전 고정 + 명령 묶기. 버전 고정은 `global.json` · `engines`로 거의 되고, 새 도구가 하나 늘어 막혔을 때 원인 후보가 늘어서 뺐다. 기기 간 버전 문제로 실제로 고생하면 얹는다.
- **just · Task · Babashka · Mix**: 사용자가 써 봐서 뺐다.
- **Make · Cake.Frosting 7.0.0 · Nuke 10.1.0**: Windows와 덜 맞거나(Make) 이 규모엔 과하다.
- **Azure Pipelines**: 사용자가 처음에 골랐다가 공식 문서를 본 뒤 GitHub Actions로 바꿨다. Microsoft Learn(2026-12-01): "Public projects in Azure DevOps are retired" — 새 조직은 공개 프로젝트를 못 만들고, 비공개 무료 몫(Microsoft 호스팅 작업 1개 · 한 번에 60분 · 월 1,800분)은 조직을 Azure 구독에 연결하고 결제 설정을 해야 받는다. 작업이 한 번에 하나라 job이 차례로 돈다. GHCR로 올리려면 GitHub 토큰을 따로 관리해야 한다 *(판단)*.
- **GitLab CI · CircleCI · Buildkite · Jenkins · Woodpecker · Dagger**: 저장소 이전 · 외부 계정 · 자체 서버가 필요하거나, CI 위에 층을 하나 더 얹는 것이다 *(판단)*.

## 감수할 것
- 스크립트 이름이 길다(`dotnet scripts/x.cs`). 자주 쓰는 것은 README에 표로 둔다.
- Testcontainers가 CI에서 Docker를 쓴다 — GitHub Ubuntu 러너에 Docker가 있다고 본다 *(판단, 첫 CI에서 확인)*.
- 배포가 자동이 아니라 사람이 명령을 쳐야 한다.

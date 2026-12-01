# 0002. 서버는 ASP.NET Core(.NET 11, C#) + EF Core로 한다

- 상태: 채택
- 날짜: 2026-12-01

## 맥락
[0001](0001-web-server-pwa.md)로 서버 + DB + PWA 구조가 정해졌다. 서버는 결제 회차 만들기 · 환율 받기 · 알림 보내기를 **예약 작업으로 믿고 돌릴 수 있어야** 하고, 데이터 모델(구독 → 가격 이력 → 결제 회차)을 탄탄하게 담아야 한다. 사용자 목적은 옛 SubLog보다 백엔드 · 프론트엔드 · DB를 정교하게 설계해 보는 것이다.

stack-research(2026-12-01 기준 `stacks/major.md` · `stacks/mid.md` · `compare.md`)에서 서버 후보를 셋으로 추렸다.

## 결정
- 서버는 **ASP.NET Core**(C#), DB 접근은 **EF Core**. 사용자 확정(2026-12-01).
- 버전은 **.NET 11**(STS). 사용자 확정(2026-12-01).
  - 2026-12-01 공식 릴리스 메타데이터(`releases-index.json`) 기준: .NET 11.0.0(SDK 11.0.100, 2026-11-10)과 .NET 10.0.15(LTS)의 지원 종료일이 **둘 다 2028-11-14**다. 지원 기간이 같으니 새 기능이 있는 11로 간다.
  - NuGet(2026-12-01): Microsoft.EntityFrameworkCore 11.0.0, Npgsql.EntityFrameworkCore.PostgreSQL 11.0.0.
- 새로 배우는 것은 웹 서버로서의 .NET이다 — Kestrel · 미들웨어 · DI · BackgroundService · HTTP API. C# · EF Core · LINQ · async/await는 SubLog 등에서 써 봤다(사용자 GitHub 저장소 목록 기준, ASP.NET Core 저장소는 없었다).
- 편집기는 VS Code(C# · C# Dev Kit 확장, 노트북에 이미 설치). 프론트는 별도 폴더로 만든다 — SDK에서 React 템플릿이 빠져서(stack-research).
- 예약 작업 · 웹 푸시 · 메일 · 인증 방식 같은 칸은 따로 고른다. 프론트(React + Vite + TS) · DB(PostgreSQL)는 이 결정에서 확정하지 않았다.

## 검토한 대안
- **Go + sqlc + goose**: 이미 익숙하고 실행 파일 하나라 가볍다. 하지만 계층 · 인증 · 검증을 다 직접 조립하고 새로 배우는 것이 적다. SubLog와 같은 언어에서 설계 차이를 비교해 보는 맛이 없다.
- **Spring Boot 4.2(Java)**: 국내 표준이고 생태계가 크다. 처음 쓰는 언어 · 프레임워크이고, 마이너마다 무료 지원이 약 13개월이라 해마다 올려야 하며 JVM 메모리가 든다.
- **.NET 10 LTS**: 지원 종료일이 11과 같아서 고를 이유가 없었다.
- **Next.js 풀스택 · Phoenix LiveView**: 서버 · 클라이언트 경계가 섞이거나(Next.js), 연결이 끊기면 화면이 멈춰 오프라인 보기와 맞지 않는다(LiveView, 이미 Itinerail에서 쓰는 중).

## 감수할 것
- .NET 11은 2026-11-10에 나왔다. 예약 작업 · 웹 푸시 같은 제3자 라이브러리가 11에서 도는지 칸마다 확인해야 한다.
- 2028-11-14 전에 다음 버전(.NET 12 LTS 등)으로 한 번 올려야 한다.
- 노트북에는 .NET 9 SDK(지원 종료)만 있다 — .NET 11 SDK를 사용자가 깐다.
- 작은 서버에 올릴 때 GC 설정(Workstation GC · 힙 한도)을 손봐야 한다(공식 "Memory management and GC" 문서, stack-research 정리).
- React SPA 템플릿이 CLI에 없어 서버 · 프론트를 따로 만들고 개발 중 프록시를 직접 맞춘다.

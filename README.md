<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** szszss (Transmog) · IcyClawz (Custom Interactions, source kept by IgorEisberg)
- **Original Repository:** EFT.Transmog · SPT-ClientMods (CustomInteractions)
- **Original Link:** https://github.com/szszss/EFT.Transmog · https://github.com/IgorEisberg/SPT-ClientMods
- **License:** Transmog: MIT · Custom Interactions: University of Illinois/NCSA ([THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md))
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## 변경 이력

전체 변경 이력 2개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

# Transmog

장비의 **겉모습만** 바꾸는 클라이언트 모드입니다. 방어력과 성능은 실제로 입은 장비 그대로입니다. 서버 모드는 없습니다.

**현재 기준 SPT 5.0**

SPT 4.1을 쓰시면 [이전 판(v1)](https://github.com/danyhappy564-cmyk/Transmog-zzap--Bootleg-/releases/tag/v1)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/Transmog-zzap--Bootleg-/tree/refs/heads/4.1)에 있습니다.

원작: [szszss/EFT.Transmog](https://github.com/szszss/EFT.Transmog) (MIT). 우클릭 메뉴는 IcyClawz의 Custom Interactions를 이 모드 안에 넣은 것이라 따로 설치하지 않아도 됩니다.

## 쓰는 법

1. 인벤토리나 창고에서 아이템을 우클릭하고 **Transmog**에 마우스를 올립니다.
2. 하위 메뉴에서 고릅니다.

| 메뉴 | 하는 일 |
|---|---|
| Set as PMC … | 그 부위가 이 아이템 모습으로 보임 |
| Hide PMC … | 그 부위를 보이지 않게 함 |
| Reset PMC … | 실제 장비 모습으로 되돌림 |

아이템이 조끼이면서 방탄복이면 두 부위 메뉴가 모두 나옵니다. 대상 부위는 방탄복, 조끼, 가방, 안경, 얼굴 가리개, 헬멧, 헤드셋, 완장입니다.

바뀐 모습은 메인 메뉴, 캐릭터 화면, 프로필 그림, 레이드 안의 내 몸(그림자 포함)에 나옵니다. 다른 사람과 봇의 모습은 건드리지 않습니다.

## 설정 (F12 → Transmog)

| 설정 | 기본값 | 설명 |
|---|---|---|
| Show Scav in transmog menu | 꺼짐 | 메뉴에 스캐브용 항목도 표시 |
| Show original equipment for Scav in the lobby | 꺼짐 | 레이드 준비 화면의 스캐브는 실제 장비로 표시 |
| Affect ingame player entity | 켜짐 | 레이드 안의 내 몸에도 적용. 레이드 중에 바꾸면 다음 레이드부터 적용 |

고른 모습은 `BepInEx/config/net.hakugyokurou.Transmog.cfg`에 저장됩니다.

## 설치

1. 릴리즈의 `Transmog-<버전>.zip`을 받아 게임 폴더에 그대로 풉니다. `BepInEx/plugins/Transmog/Transmog.dll`이 생기면 됩니다.
2. 예전 `Transmog.dll`이 다른 자리에 있으면 지웁니다. 같은 모드가 두 개 있으면 안 됩니다.

문제가 생기면 `BepInEx/LogOutput.log`를 함께 보내 주세요.

## 빌드

```
dotnet build Transmog.csproj -c Release
```

결과는 `release/Transmog-<버전>.zip`입니다.

## 라이선스

Transmog는 MIT, Custom Interactions는 University of Illinois/NCSA 라이선스입니다. 전문은 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)에 있습니다.

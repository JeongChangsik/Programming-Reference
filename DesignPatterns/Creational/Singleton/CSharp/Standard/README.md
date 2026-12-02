# Lazy Generic Singleton
일반 .NET JIT 환경 대상. private 기본 생성자 하나와 sealed 파생 타입을 사용한다. Reflection은 일반적인 외부 생성만 제한하며 보안 경계가 아니다. 초기화 예외는 Lazy에 캐시된다. AOT/트리밍 미지원.
근거: https://learn.microsoft.com/dotnet/api/system.threading.lazythreadsafetymode

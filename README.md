# Strihač ticha

Aplikácia automaticky nájde a vystrihne tiché miesta z videa.

## Ako spustiť

1. Otvor `StrihacTicha.sln` vo **Visual Studio 2022** alebo novšom (na Windows).
2. Stiahni **FFmpeg** (zadarmo): <https://www.gyan.dev/ffmpeg/builds/> → *ffmpeg-release-essentials.zip*
3. Zo zipu skopíruj súbor `bin/ffmpeg.exe` do priečinka `StrihacTicha/`, vedľa súboru `StrihacTicha.csproj`.
4. Stlač **F5**.

`ffmpeg.exe` nie je súčasťou repozitára, lebo je väčší ako 100 MB (limit GitHubu).

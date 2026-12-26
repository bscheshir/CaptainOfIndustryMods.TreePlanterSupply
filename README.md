# TreePlanterSupply

Script mod for **Captain of Industry** (C# DLL).

## What the mod does

New tree planters (diesel and hydrogen) come equipped with a radio, letting you assign flatbed trucks to deliver saplings directly in the field.

- Replace tree planters created before enabling the mod with newly built ones: older units lack a radio and cannot accept truck assignments.
- Assigned flatbed trucks load saplings from forestry tower storages or zone storages.
- Trucks follow the new planter, refill it when empty, and top it up before leaving for fuel.

## Project layout

- `src/TreePlanterSupply/TreePlanterSupply.slnx` — Visual Studio solution (root files `.gitattributes`, `.gitignore`, and `README.md` are linked under the `/common/` solution folder).
- `src/TreePlanterSupply/TreePlanterSupply.csproj` — mod project.
- `src/TreePlanterSupply/Directory.Build.props.example` — tracked template for local build settings.
- `src/TreePlanterSupply/Directory.Build.props` — local build settings (ignored by Git).

## Local build (if not installed from COI Hub)

If you install the mod via COI Hub or the in-game mod browser, skip this section. These steps are only needed to build from source locally:

1. Copy `src/TreePlanterSupply/Directory.Build.props.example` to `src/TreePlanterSupply/Directory.Build.props`.
2. Set `<COI_ROOT>` to your Captain of Industry installation directory, for example:

   ```xml
   <COI_ROOT>C:\Program Files (x86)\Steam\steamapps\common\Captain of Industry</COI_ROOT>
   ```

3. Open `src/TreePlanterSupply/TreePlanterSupply.slnx` in Visual Studio (or run `dotnet build`) to build the mod.

## Troubleshooting and docs

- Game and mod logs are written to `%APPDATA%/Captain of Industry/Logs`.
- Official Captain of Industry modding guide: https://coigame.com/Modding

---

# Выделенные грузовики для снабжения лесопосадочных машин саженцами (TreePlanterSupply)

Скриптовый мод для **Captain of Industry** (C# DLL).

## Что делает мод

Новые лесопосадочные машины (дизельные и водородные `(H)`) оснащаются рацией, что позволяет назначать грузовики для доставки груза «Саженец» прямо в поле.

- Замените лесопосадочные машины, построенные до включения мода, на новые: у старых машин нет рации, и назначать к ним грузовики нельзя.
- Назначенные бортовые грузовики загружают саженцы со складов объекта «Лесохозяйственная вышка» или складов зон.
- Грузовики следуют за новой лесопосадочной машиной, пополняют её, когда она пустеет, и дозагружают перед уездом на заправку.

## Структура проекта

- `src/TreePlanterSupply/TreePlanterSupply.slnx` — решение Visual Studio (корневые файлы `.gitattributes`, `.gitignore` и `README.md` привязаны в виртуальной папке `/common/`).
- `src/TreePlanterSupply/TreePlanterSupply.csproj` — проект мода.
- `src/TreePlanterSupply/Directory.Build.props.example` — отслеживаемый в Git шаблон локальных настроек сборки.
- `src/TreePlanterSupply/Directory.Build.props` — локальные настройки сборки (исключены из Git).

## Локальная сборка (если мод установлен не с COI Hub)

Если вы ставите мод через COI Hub или встроенный браузер модов в игре, этот раздел можно пропустить. Шаги ниже нужны только для локальной сборки из исходников:

1. Скопируйте `src/TreePlanterSupply/Directory.Build.props.example` в `src/TreePlanterSupply/Directory.Build.props`.
2. Укажите в `<COI_ROOT>` путь к установленной Captain of Industry, например:

   ```xml
   <COI_ROOT>C:\Program Files (x86)\Steam\steamapps\common\Captain of Industry</COI_ROOT>
   ```

3. Откройте `src/TreePlanterSupply/TreePlanterSupply.slnx` в Visual Studio (или выполните `dotnet build`) для сборки мода.

## Диагностика и документация

- Логи игры и модов пишутся в `%APPDATA%/Captain of Industry/Logs`.
- Официальный гайд по моддингу Captain of Industry: https://coigame.com/Modding

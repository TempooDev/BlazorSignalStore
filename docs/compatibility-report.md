# Informe de estado y compatibilidad (diciembre 2026)

Las referencias `archivo:línea` apuntan al commit base `78c7e79`.

## Inventario inicial

- Librería `net8.0`, versión 0.1.1; paquetes `Microsoft.AspNetCore.Components` y `DependencyInjection.Abstractions` 8.0.0.
- Un ejemplo (`samples/BlazorSignalStore.Demo`, WebAssembly independiente) y 94 pruebas xUnit/bUnit.
- .NET 8 y 9 terminaron su soporte el 2026-11-10; hoy las versiones vigentes son .NET 10 (LTS) y .NET 11.

## Bloqueantes (corregidos)

| Hallazgo | Referencia |
|---|---|
| El SDK fijado (9.0) impide compilar con un SDK actual | `global.json:3` |
| La referencia de API describe tipos y métodos que no existen (`UseSignal`, `AddBlazorSignalStore`, SignalR) | `docs/api-reference.md:118`, `:152`; `docs/README.md:3` |
| Los ejemplos de `Computed` sin dependencias nunca se actualizan | `README.md:105`, `docs/getting-started.md:117` |

## Importantes (corregidos)

| Hallazgo | Referencia |
|---|---|
| Sin target para .NET actual; CI instala solo 8.0 (workflows pendientes) | `src/BlazorSignalStore/BlazorSignalStore.csproj:4`, `.github/workflows/ci.yml:13` |
| Reflexión incompatible con trimming/AOT; dependencias no válidas ignoradas en silencio | `src/BlazorSignalStore/Core/Computed.cs:50` |
| `useSignal` re-renderiza por reflexión y oculta excepciones | `src/BlazorSignalStore/Core/SignalHooks.cs:104` |
| `useSignal` devolviendo `Func<T>` no permite desuscribirse: fuga por cada instancia de componente. Corregido **solo** al heredar `SignalComponentBase` | `src/BlazorSignalStore/Core/SignalHooks.cs:51` |
| `AddSignalStore<T>` sin anotación de trimming | `src/BlazorSignalStore/ServiceCollectionExtensions.cs:19` |
| Guía con registro de Blazor Server antiguo, sin render modes | `docs/getting-started.md:30` |
| README anuncia una conversión a `Func<T>` inexistente en `Signal<T>` | `README.md:137` |
| Paquetes con avisos de seguridad al pasar a .NET 10 (SourceLink, AngleSharp) | `Directory.Build.props:37`, `tests/BlazorSignalStore.Tests/BlazorSignalStore.Tests.csproj:26` |

## Opcionales (pendientes)

| Hallazgo | Referencia |
|---|---|
| `Signal<T>` no sincroniza escrituras concurrentes | `src/BlazorSignalStore/Core/Signal.cs:26` |
| `Computed<T>.Value` se puede asignar desde fuera | `src/BlazorSignalStore/Core/Signal.cs:26` |
| `AssemblyVersion=$(Version)` rompe versiones preliminares (`0.2.0-rc1`) | `Directory.Build.props:32` |
| Dependencias de prueba antiguas (bUnit 1.x, FluentAssertions 6) | `tests/BlazorSignalStore.Tests/BlazorSignalStore.Tests.csproj:26` |
| `tests/README.md` desactualizado | `tests/README.md:55` |

## Verificación

- `dotnet build`: 0 errores, 0 advertencias (analizadores de trimming/AOT activos).
- `dotnet test`: 99/99 en `net10.0`; también 99/99 compilando temporalmente para `net8.0` sobre el runtime 10.
- Paquete local `0.2.0-local` en plantillas nuevas, con el código del README: `dotnet new blazor` en .NET 11 y 10
  (compila y prerenderiza `Count: 0`), y `--interactivity Auto` en .NET 11 publicado en Release.
- **No verificado:** clics e interactividad en un navegador (Server, WebAssembly, Auto) y la demo en navegador.
- **Pendiente:** cambiar `8.0.x` por `10.0.x` en `.github/workflows/{ci,release,security}.yml`; el token del agente no
  puede modificar workflows. El parche está en la descripción del PR.

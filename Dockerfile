# 构建 Element-Blazor 演示站（Blazor WebAssembly）的静态产物并用 nginx 托管。
# 原 Dockerfile 指向 template/Samples/Renders/ServerRender/Element.ServerRender.csproj：
# 仓库里既没有 template（单数）目录，也没有那个示例项目（只有一个 2020 年的 VS 模板 zip），
# docker build 第一步 restore 就必失败，ENTRYPOINT 里的 Element.ServerRender.dll 同样不存在。
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "demo/Element.Blazor.Demo/Element.Blazor.Demo.csproj"
RUN dotnet publish "demo/Element.Blazor.Demo/Element.Blazor.Demo.csproj" -c Release -o /app/publish --no-restore

FROM nginx:alpine AS final
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
EXPOSE 80

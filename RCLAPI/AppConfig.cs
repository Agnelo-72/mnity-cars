namespace RCLAPI;

// Configuração geral usada pelas aplicações Web e MAUI.
// BaseUrl é o endereço da API (deve terminar em "/").
public static class AppConfig
{
    // Por defeito, a API local. Para a app Android (emulador), usar o URL do Dev Tunnel
    // que expõe a API, por exemplo: "https://<id>-7148.<regiao>.devtunnels.ms/"
    public static string BaseUrl = "https://localhost:7148/";
}

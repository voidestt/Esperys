//UNITY_SHADER_NO_UPGRADE
#ifndef TOON_LIGHTING_INCLUDED
#define TOON_LIGHTING_INCLUDED

void GetMainLightData_float(out float3 Direction, out float3 Color, out float ShadowAtten) {
#ifdef SHADERGRAPH_PREVIEW
    // Данные для превью в редакторе (чтобы граф не был чёрным)
    Direction = float3(0.5, 0.5, 0);
    Color = float3(1, 1, 1);
    ShadowAtten = 1;
#else
    // Получаем реальные данные света в URP
    Light mainLight = GetMainLight();
    Direction = mainLight.direction;
    Color = mainLight.color;
    ShadowAtten = mainLight.shadowAttenuation;
#endif
}
#endif
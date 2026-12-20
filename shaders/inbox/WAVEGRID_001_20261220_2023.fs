/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Isometric Wave Grid",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 45-degree isometric acoustic wave mesh",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hueShift(vec3 color, float hue) {
    const vec3 k = vec3(0.57735, 0.57735, 0.57735);
    float cosAngle = cos(hue * 6.2831853);
    return color * cosAngle + cross(k, color) * sin(hue * 6.2831853) + k * dot(k, color) * (1.0 - cosAngle);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioWave = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 0.2;
    
    // 45 Degree Rotation
    vec2 rotUV = vec2(uv.x - uv.y, uv.x + uv.y) * 0.7071 * uScale;
    
    float wave = 0.0;
    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        wave += sin(rotUV.x * 0.5 + t + fi) * cos(rotUV.y * 0.5 - t * 0.8 + fi);
    }
    wave *= (uAmplitude + audioWave);
    
    vec2 grid = fract(rotUV + wave) - 0.5;
    float line = min(abs(grid.x), abs(grid.y));
    float lineGlow = 0.008 / (line + 0.001);
    
    // Intersect nodes SDF
    float node = length(grid);
    float nodeGlow = smoothstep(uNodeSize, 0.0, node);
    
    vec3 cCyan = vec3(0.0, 0.9, 1.0);
    vec3 cIce = vec3(0.8, 0.95, 1.0);
    
    vec3 col = cCyan * lineGlow + cIce * nodeGlow * 2.0;
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = hueShift(col, hueShift);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

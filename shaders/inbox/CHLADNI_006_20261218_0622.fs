/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Chladni 2D Standing Wave Resonance Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale * 2.0;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float sub = pow(clamp(max(uAudioSub, audioBass), 0.0, 1.0), 2.5);

    float a = cos(t) + sub * 0.5;
    float b = sin(t);
    float n = uModeN + sin(t * 0.5) * 0.5;
    float m = uModeM + cos(t * 0.5) * 0.5;
    float pi = 3.14159265;

    float fx = a * sin(n * pi * uv.x) * sin(m * pi * uv.y) + b * sin(m * pi * uv.x) * sin(n * pi * uv.y);
    vec2 grad = vec2(dFdx(fx), dFdy(fx));
    float d = abs(fx) / max(length(grad), 0.0001);
    float filament = exp(-d * (0.005 / uLineWidth));

    vec3 baseCol = 0.5 + 0.5 * cos(vec3(0.0, 0.33, 0.67) * 6.283 + fx * 2.0 + hueShift * 6.283);
    vec3 col = baseCol * filament * (1.0 + sub * 1.5);
    float edgeMask = smoothstep(1.5 * uScale, 1.2 * uScale, length(uv));
    col *= edgeMask;

    float luma = max(col.r, max(col.g, col.b));
    col = smoothstep(0.02, 0.08, luma) * col;
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

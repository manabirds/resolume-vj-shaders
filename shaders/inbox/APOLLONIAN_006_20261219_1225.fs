/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audio = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

    vec2 p = uv * (uScale + audio * 0.3);
    float s = 1.0;
    float fold = 0.5 + uFoldOffset * 0.3;

    for (int i = 0; i < 8; i++) {
        p = abs(p - fold) - fold;
        float r2 = dot(p, p);
        float k = 1.05 / max(r2, 0.08);
        p *= k;
        s *= k;
        p += vec2(sin(t * 0.5) * 0.08, cos(t * 0.5) * 0.08);
    }

    float d = abs(length(p) - 0.8) / s;
    float ringGlow = (uGlow * (1.0 + audio * 1.5)) / (d + 0.0015);

    vec3 colCyan = vec3(0.0, 0.85, 1.0);
    vec3 colGold = vec3(1.0, 0.75, 0.2);
    vec3 col = mix(colCyan, colGold, clamp(length(p) * 0.25, 0.0, 1.0));
    col *= ringGlow;

    float vignette = smoothstep(1.3, 0.2, length(uv));
    col *= vignette;

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}

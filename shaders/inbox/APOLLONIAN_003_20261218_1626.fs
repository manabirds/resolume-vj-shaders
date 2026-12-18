/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    vec2 p = uv * uScale;
    float s = 1.0;
    float fold = 0.5 + uFoldOffset + sin(t) * 0.05;

    for (int i = 0; i < 7; i++) {
        p = abs(p - floor(p + 0.5)) - fold;
        float d2 = dot(p, p);
        float k = (1.15 + audio * 0.2) / max(d2, 0.0001);
        p *= k;
        s *= k;
    }

    float d = (length(p) - 0.25) / s;
    float ring = smoothstep(uGlow, 0.0, abs(d));
    float glow = exp(-abs(d) * (30.0 / uGlow)) * 0.5;

    vec3 colCyan = vec3(0.0, 0.85, 1.0);
    vec3 colGold = vec3(1.0, 0.7, 0.2);
    vec3 col = mix(colCyan, colGold, clamp(s * 0.001, 0.0, 1.0));
    col = col * (ring * 1.5 + glow) * (1.0 + audio * 1.5);

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

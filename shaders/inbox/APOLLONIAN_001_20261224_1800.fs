/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Apollonian Gasket Fractal", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float audioKick = shapeAudio(audioBass);
    vec2 p = uv;
    float s = 1.0;
    for(int i = 0; i < 7; i++) {
        p = abs(p - floor(p + 0.5) + uFoldOffset * 0.1);
        float dotp = max(dot(p, p), 0.0001);
        p /= dotp;
        s *= 1.0 / dotp;
    }
    float d = abs(length(p) - (0.5 + audioKick * 0.2)) / s;
    float f = fwidth(d);
    float glow = smoothstep(0.0, max(uGlow, f), d);
    vec3 col = vec3(0.0, 0.85, 1.0) * (1.0 - glow) * (1.0 + audioKick * 1.5);
    col += vec3(1.0, 0.7, 0.1) * (1.0 - smoothstep(0.0, 0.05, d)) * 0.5;
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

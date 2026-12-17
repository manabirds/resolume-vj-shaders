/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float causticChannel(vec2 uv, float t, float offset) {
    vec2 p = uv;
    float d = 0.0;
    for (int i = 1; i <= 3; i++) {
        float fi = float(i);
        vec2 shift = vec2(cos(t * 0.7 + fi + offset), sin(t * 0.5 + fi * 1.5 + offset));
        p += shift * (uWarp / fi);
        d += sin(p.x * fi + t) * cos(p.y * fi - t);
    }
    return pow(0.12 / (abs(d) + 0.05), uGlow);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uScale;

    float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    p *= (1.0 - kick * 0.08);

    float r = causticChannel(p, t, -uDispersion);
    float g = causticChannel(p, t, 0.0);
    float b = causticChannel(p, t, uDispersion);

    vec3 col = vec3(r * 0.3 + g * 0.1, g * 0.8 + b * 0.2, b * 1.1 + r * 0.2);
    col += vec3(0.02, 0.05, 0.1);
    col *= (1.0 + kick * 0.8);

    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}

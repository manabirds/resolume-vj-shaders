/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Shimmering optical caustics ripple across transparent crystal planes, refracting light into distinct red, green, and blue chromatic dispersion networks.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float causticPattern(vec2 uv, float t) {
    vec2 p = uv;
    float v = 0.0;
    for (int i = 1; i < 4; i++) {
        float fi = float(i);
        p += vec2(sin(p.y * fi + t), cos(p.x * fi - t)) / fi * 0.5;
        v += abs(sin(p.x + p.y + t));
    }
    return pow(1.0 / (v + 0.1), uGlow);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = TIME * uSpeed + phase * 6.2831853;
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float r = causticPattern(uv + vec2(uDispersion, 0.0), t + aLow);
    float g = causticPattern(uv, t + aLow);
    float b = causticPattern(uv - vec2(uDispersion, 0.0), t + aLow);
    
    vec3 col = vec3(r, g, b);
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}

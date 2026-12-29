/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Luminous Lissajous Curves [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float segDist(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

vec3 hue(vec3 col, float h) {
    vec3 k = vec3(0.57735);
    float c = cos(h * 6.2831853);
    return col * c + cross(k, col) * sin(h * 6.2831853) + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
    float d1 = 1e5, d2 = 1e5, d3 = 1e5;
    vec2 p1_prev = vec2(sin(uFreqA * 0.0 + loopT), sin(uFreqB * 0.0)) * 0.38;
    vec2 p2_prev = vec2(sin(uFreqA * 0.0 + loopT + 0.25), sin(uFreqB * 0.0 + 0.12)) * 0.38;
    vec2 p3_prev = vec2(sin(uFreqA * 0.0 + loopT + 0.5), sin(uFreqB * 0.0 + 0.25)) * 0.38;

    for (int i = 1; i <= 48; i++) {
        float s = float(i) / 48.0 * 6.2831853;
        vec2 p1 = vec2(sin(uFreqA * s + loopT), sin(uFreqB * s)) * 0.38;
        vec2 p2 = vec2(sin(uFreqA * s + loopT + 0.25), sin(uFreqB * s + 0.12)) * 0.38;
        vec2 p3 = vec2(sin(uFreqA * s + loopT + 0.5), sin(uFreqB * s + 0.25)) * 0.38;
        d1 = min(d1, segDist(uv, p1_prev, p1));
        d2 = min(d2, segDist(uv, p2_prev, p2));
        d3 = min(d3, segDist(uv, p3_prev, p3));
        p1_prev = p1; p2_prev = p2; p3_prev = p3;
    }

    float g = uGlow * (1.0 + audioBoost * 1.5);
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.9, 1.0) * (g / (d1 * d1 * 40.0 + g * 2.0));
    col += vec3(0.1, 1.0, 0.6) * (g / (d2 * d2 * 40.0 + g * 2.0)) * 0.7;
    col += vec3(1.0, 0.9, 1.0) * (g / (d3 * d3 * 40.0 + g * 2.0)) * 0.4;
    col += vec3(1.0) * (g * 0.3 / (d1 + 0.003));

    col = hue(col, hueShift);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

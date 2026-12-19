/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(43.12, 89.45))) * 43758.5453);
}

float vnoise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float ridgedFBM(vec2 p) {
    float v = 0.0;
    float amp = 0.6;
    for (int i = 0; i < 4; i++) {
        float n = 1.0 - abs(vnoise(p) * 2.0 - 1.0);
        v += amp * n * n;
        p = p * 2.1 + vec2(1.4, 2.7);
        amp *= 0.48;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float theta = atan(uv.y, uv.x);
    float r = length(uv);

    float sym = max(1.0, floor(uSymmetry));
    theta = abs(mod(theta, 6.2831853 / sym) - 3.14159265 / sym);
    uv = vec2(cos(theta), sin(theta)) * r;

    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 tOffset = vec2(cos(loopT), sin(loopT)) * 0.8;

    vec2 p = uv * uScale + tOffset;
    float warp1 = ridgedFBM(p);
    float warp2 = ridgedFBM(p + warp1 * 0.75 + tOffset.yx);
    float filament = ridgedFBM(p + warp2 * 1.2);
    filament = pow(clamp(filament, 0.0, 1.0), uTightness);

    float audBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 1.5;
    filament *= (1.0 + audBoost) * exp(-r * 1.8);

    vec3 col = mix(vec3(0.1, 0.5, 1.0), vec3(0.8, 0.2, 1.0), sin(r * 8.0 + loopT) * 0.5 + 0.5);
    col = mix(col, vec3(1.0), filament * 0.8) * filament * 3.0;

    // ACES Tonemap
    vec3 aCol = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float maxC = max(aCol.r, max(aCol.g, aCol.b));
    aCol *= smoothstep(0.015, 0.06, maxC);

    float alpha = uAlphaMode ? clamp(maxC * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(aCol, alpha);
}

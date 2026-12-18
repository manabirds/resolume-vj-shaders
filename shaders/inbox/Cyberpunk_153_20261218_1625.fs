/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGateCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uGlowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float loopProgress = t / 8.0;
    float audio = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

    vec3 col = vec3(0.0);
    float seg = 1.0 / uGateCount;

    for (int i = 0; i < 8; i++) {
        if (float(i) >= uGateCount) break;
        float fi = float(i) / uGateCount;
        float z = fract(fi - loopProgress * 2.0);
        if (z < 0.01) continue;

        float scale = 0.04 / (z * z);
        vec2 guv = uv * scale;
        float rotA = sin(z * 3.14159) * 0.3;
        mat2 m = mat2(cos(rotA), -sin(rotA), sin(rotA), cos(rotA));
        guv = m * guv;

        float d = abs(sdHexagon(guv, 1.0)) / scale;
        float beam = smoothstep(0.012, 0.0, d);
        float halo = exp(-d * 22.0) * uGlowIntensity;

        vec3 gateCol = mix(vec3(0.0, 0.95, 1.0), vec3(1.0, 0.1, 0.6), fract(fi + z * 0.5));
        col += gateCol * (beam * 1.5 + halo) * (1.0 - z) * (1.0 + audio * 1.5);
    }

    float centerHalo = exp(-length(uv) * 8.0) * 0.25;
    col += vec3(0.0, 0.8, 1.0) * centerHalo;

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Liquid Chrome Metaballs [Layer4]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 cosinePalette(vec3 r, float shift) {
    vec3 a = vec3(0.5), b = vec3(0.5), c = vec3(1.0), d = vec3(0.0, 0.33, 0.67) + shift;
    return a + b * cos(6.2831853 * (c * (r.x * 0.5 + r.y * 0.5) + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    float eps = 0.003;
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    int count = int(clamp(uBlobCount + 0.5, 3.0, 10.0));

    for (int i = 0; i < 10; i++) {
        if (i >= count) continue;
        float fi = float(i);
        vec2 c = vec2(sin(t + fi * 1.25), cos(t * 0.8 + fi * 1.75)) * (0.28 + 0.05 * sin(fi));
        vec2 d = uv - c;
        float r = (0.13 + 0.02 * cos(fi * 2.0)) * (1.0 + bass * 0.35);
        float r2 = r * r;
        float dist2 = dot(d, d) + eps;
        float pot = r2 / dist2;
        phi += pot;
        grad -= (2.0 * pot / dist2) * d;
    }

    float mask = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, phi);
    vec3 col = vec3(0.0);
    if (mask > 0.001) {
        vec3 N = normalize(vec3(grad * 0.25, 1.0));
        vec3 I = vec3(0.0, 0.0, -1.0);
        vec3 R = reflect(I, N);
        vec3 baseChrome = cosinePalette(R, hueShift);
        float fresnel = pow(1.0 - max(dot(N, -I), 0.0), 3.0);
        col = pow(baseChrome, vec3(uChromeContrast)) * 1.2;
        col += vec3(0.0, 0.9, 1.0) * fresnel * (1.5 + bass * 2.0);
        col += vec3(1.0) * pow(max(R.z, 0.0), 24.0);
    }

    col *= mask;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

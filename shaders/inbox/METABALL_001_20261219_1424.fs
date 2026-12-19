/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float aud = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    float pot = 0.0;
    vec2 grad = vec2(0.0);
    int count = int(clamp(uBlobCount, 3.0, 10.0));

    for (int i = 0; i < 10; i++) {
        if (i >= count) break;
        float fi = float(i);
        float a1 = loopT + fi * (6.2831853 / float(count));
        float a2 = loopT * 1.5 + fi * 2.3;
        vec2 center = vec2(cos(a1) * 0.38 + sin(a2) * 0.12, sin(a1 * 1.2) * 0.38 + cos(a2) * 0.1);
        vec2 d = uv - center;
        float r2 = 0.035 * (1.0 + aud * 0.5);
        float d2 = dot(d, d) + 0.001;
        float p = r2 / d2;
        pot += p;
        grad -= (2.0 * r2 / (d2 * d2)) * d;
    }

    float edge = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, pot);
    vec3 N = normalize(vec3(-grad, 2.8));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 R = reflect(-V, N);

    // Studio Cosine Palette
    vec3 chrome = 0.5 + 0.5 * cos(6.2831853 * (R.y * 0.6 + vec3(0.0, 0.2, 0.4)));
    chrome = pow(chrome, vec3(uChromeContrast));
    float rim = pow(1.0 - max(dot(N, V), 0.0), 2.5);
    vec3 neonRim = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.1, 1.0), sin(loopT) * 0.5 + 0.5) * rim * 2.0;

    vec3 finalCol = (chrome + neonRim) * edge;
    gl_FragColor = vec4(finalCol, 1.0);
}

/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 inferno(float t) {
    t = clamp(t, 0.0, 1.0);
    vec3 c0 = vec3(0.0, 0.0, 0.05);
    vec3 c1 = vec3(0.15, 0.05, 0.45);
    vec3 c2 = vec3(0.75, 0.1, 0.4);
    vec3 c3 = vec3(0.98, 0.55, 0.05);
    vec3 c4 = vec3(1.0, 0.98, 0.6);

    if (t < 0.25) return mix(c0, c1, t * 4.0);
    if (t < 0.5) return mix(c1, c2, (t - 0.25) * 4.0);
    if (t < 0.75) return mix(c2, c3, (t - 0.5) * 4.0);
    return mix(c3, c4, (t - 0.75) * 4.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 cT = vec2(cos(loopT), sin(loopT));

    vec2 p = uv * uScale;
    float waves = sin(p.x * 2.0 + cT.x * 2.0) * cos(p.y * 2.0 + cT.y * 2.0);
    float rotW = sin(dot(p, vec2(0.8, 0.6)) * 3.0 - loopT);
    float swirl = sin(length(p) * 3.5 - loopT * 1.5);

    float T = waves * 0.35 + rotW * 0.35 + swirl * 0.3;
    T = T * 0.5 + 0.5 + uHeatBias;
    T += pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.4;
    T = clamp(T, 0.0, 1.0);

    float iso = fract(T * 12.0);
    float contour = smoothstep(0.0, 0.08, iso) * (1.0 - smoothstep(0.92, 1.0, iso));
    T = mix(T, floor(T * 12.0) / 12.0, uContourBoost * 0.4);

    vec3 col = inferno(T);
    col += vec3(0.9, 0.8, 1.0) * (1.0 - contour) * uContourBoost * 0.5;

    gl_FragColor = vec4(col, 1.0);
}

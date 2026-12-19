/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

float noise(float x) {
    float i = floor(x);
    float f = fract(x);
    float u = f * f * (3.0 - 2.0 * f);
    return mix(hash11(i), hash11(i + 1.0), u);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audio = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);

    vec3 col = vec3(0.0);
    float core = 0.003 / (r * r + 0.003);
    col += vec3(0.4, 0.7, 1.0) * core * 0.4;

    for (int i = 0; i < 10; i++) {
        if (float(i) >= uArcCount) break;
        float fi = float(i);
        float baseAngle = (fi / uArcCount) * 6.2831853 + sin(t * 0.5 + fi) * 0.3;
        float wave = sin(r * 22.0 - t * 4.0 + fi) * 0.12;
        float n = (noise(r * 14.0 + fi * 5.0 + t * 3.0) - 0.5) * 0.28 * uTurbulence * (1.0 + audio * 1.5);
        float arcAngle = baseAngle + wave + n;
        
        float diffAngle = abs(mod(theta - arcAngle + 3.1415926, 6.2831853) - 3.1415926);
        float arcDist = diffAngle * r;
        float intensity = 0.0018 / (arcDist + 0.0025);
        
        vec3 arcColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.7, 0.2, 1.0), fract(fi * 0.35 + hueShift));
        arcColor = mix(arcColor, vec3(1.0), clamp(0.0006 / (arcDist + 0.001), 0.0, 1.0));
        col += arcColor * intensity;
    }

    float mask = smoothstep(uRadius, uRadius * 0.5, r);
    col *= mask;
    col += col * audio * 1.2;

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}

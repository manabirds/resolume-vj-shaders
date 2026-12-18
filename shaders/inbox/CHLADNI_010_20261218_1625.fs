/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359

float chladni(vec2 p, float n, float m, float a, float b) {
    return a * sin(n * PI * p.x) * sin(m * PI * p.y) + b * sin(m * PI * p.x) * sin(n * PI * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;

    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float a = cos(t);
    float b = sin(t);

    float eps = 0.002;
    float f = chladni(uv, uModeN, uModeM, a, b);
    float fx = chladni(uv + vec2(eps, 0.0), uModeN, uModeM, a, b) - f;
    float fy = chladni(uv + vec2(0.0, eps), uModeN, uModeM, a, b) - f;
    vec2 grad = vec2(fx, fy) / eps;
    float d = abs(f) / max(length(grad), 0.0001);

    float audio = pow(clamp(uAudioSub, 0.0, 1.0), 2.5);
    float w = uLineWidth * (1.0 + audio * 0.8);
    float line = smoothstep(w, 0.0, d);
    float glow = exp(-d * (35.0 / (1.0 + audio)));

    vec3 colCyan = vec3(0.1, 0.8, 1.0);
    vec3 colMagenta = vec3(1.0, 0.15, 0.8);
    vec3 col = mix(colCyan, colMagenta, 0.5 + 0.5 * sin(length(uv) * 4.0 - t));
    col = col * (line * 1.5 + glow * 0.8) * (1.0 + audio * 1.5);

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(luma * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

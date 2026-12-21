/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 2D Standing-Wave Chladni Resonance Filaments",
  "TYPE": "generator",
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

float chladni(vec2 p, float a, float b, float n, float m) {
    return a * sin(n * PI * p.x) * sin(m * PI * p.y) + b * sin(m * PI * p.x) * sin(n * PI * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;

    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 2.0 * PI;
    float a = cos(loopT);
    float b = sin(loopT);
    float subBoost = pow(clamp(uAudioSub, 0.0, 1.0), 2.5) + audioBass * 0.5;

    // Numerical gradient for uniform filament thickness
    vec2 eps = vec2(0.002, 0.0);
    float f = chladni(uv, a, b, uModeN, uModeM);
    float fx = (chladni(uv + eps.xy, a, b, uModeN, uModeM) - f) / eps.x;
    float fy = (chladni(uv + eps.yx, a, b, uModeN, uModeM) - f) / eps.x;
    float grad = max(length(vec2(fx, fy)), 0.001);
    float d = abs(f) / grad;

    float filament = smoothstep(uLineWidth, 0.0, d);
    float glow = 0.015 / (d + 0.02);
    float centerMask = smoothstep(0.95, 0.3, length(uv / uScale));

    vec3 cCyan = vec3(0.0, 0.9, 1.0);
    vec3 cMagenta = vec3(1.0, 0.2, 0.7);
    vec3 col = mix(cCyan, cMagenta, 0.5 + 0.5 * sin(loopT + uv.x * 2.0));
    col = (col * filament * 1.5 + col * glow * 0.6) * centerMask;
    col *= (1.0 + subBoost * 2.0);

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

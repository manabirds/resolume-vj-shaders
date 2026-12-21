/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing Truchet Tile Arc Circuits with Traveling Pulses",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

vec3 drawTruchet(vec2 uv, float scale, float speed, float bassBoost) {
    vec2 st = uv * scale;
    vec2 ipos = floor(st);
    vec2 fpos = fract(st) - 0.5;
    float rnd = hash21(ipos);
    if (rnd > 0.5) fpos.x = -fpos.x;

    vec2 p1 = fpos - vec2(0.5, 0.5);
    vec2 p2 = fpos - vec2(-0.5, -0.5);
    float d1 = abs(length(p1) - 0.5);
    float d2 = abs(length(p2) - 0.5);
    float d = min(d1, d2);
    vec2 activeP = (d1 < d2) ? p1 : p2;
    float angle = atan(activeP.y, activeP.x);

    float loopT = mod(TIME * speed, 8.0) / 8.0 * 2.0 * PI;
    float pulse = sin(angle * 3.0 + loopT * 2.0 + rnd * 6.28);
    pulse = pow(clamp(pulse * 0.5 + 0.5, 0.0, 1.0), 3.0);

    float line = smoothstep(uLineWidth, 0.005, d);
    float glow = 0.015 / (d + 0.02);
    vec3 cBase = mix(vec3(0.0, 0.5, 1.0), vec3(0.2, 1.0, 0.8), rnd);
    vec3 cPulse = vec3(1.0, 0.95, 0.85) * pulse * (1.5 + bassBoost * 3.0);
    return (cBase * line + cBase * glow * 0.4 + cPulse * line) * smoothstep(0.85, 0.2, length(uv));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bassBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + audioBass * 0.5;
    vec3 col = drawTruchet(uv, uScale, uSpeed, bassBoost);
    if (uMultiScale > 0.05) {
        col += drawTruchet(uv + 0.2, uScale * 2.0, uSpeed * 1.3, bassBoost) * uMultiScale * 0.6;
    }
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

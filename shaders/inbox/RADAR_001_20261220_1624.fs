/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Tactical Polar Radar Sweep",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float TWO_PI = 6.28318530718;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    if (theta < 0.0) theta += TWO_PI;

    float loopT = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
    float sweepAngle = mod(loopT * 2.0, TWO_PI);
    float angDiff = mod(sweepAngle - theta + TWO_PI, TWO_PI);
    float sweepTrail = exp(-uSweepFade * angDiff) * step(r, 0.48);

    float rings = abs(fract(r * uRings) - 0.5);
    float ringLines = smoothstep(0.03, 0.0, rings) * step(r, 0.48) * 0.35;
    float outerRing = smoothstep(0.005, 0.0, abs(r - 0.48));

    float crosshairs = (smoothstep(0.003, 0.0, abs(uv.x)) + smoothstep(0.003, 0.0, abs(uv.y))) * step(r, 0.48) * 0.4;
    float highBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

    vec3 col = vec3(0.0, 0.8, 0.9) * sweepTrail * 1.5;
    col += vec3(0.0, 0.5, 0.7) * (ringLines + crosshairs);
    col += vec3(0.2, 0.9, 1.0) * outerRing;

    for (int i = 0; i < 8; i++) {
        if (float(i) >= uBlipCount) break;
        float fi = float(i);
        float bAng = fract(fi * 0.381966) * TWO_PI;
        float bDist = 0.12 + fract(fi * 0.618033) * 0.32;
        vec2 bPos = vec2(cos(bAng), sin(bAng)) * bDist;
        float blipDiff = mod(sweepAngle - bAng + TWO_PI, TWO_PI);
        float blipFade = exp(-blipDiff * 3.0) * (1.0 + highBoost * 3.0);
        float bGlow = 0.004 / (length(uv - bPos) + 0.003) * blipFade;
        col += vec3(0.8, 1.0, 0.9) * bGlow;
    }

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

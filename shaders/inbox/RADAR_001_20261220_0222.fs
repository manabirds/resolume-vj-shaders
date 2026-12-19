/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar radar sweep with concentric range rings and target blips on pure black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float TWO_PI = 6.28318530718;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    if (theta < 0.0) theta += TWO_PI;

    float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
    float rot = loopT * TWO_PI;

    vec3 col = vec3(0.0);

    float ringFrac = fract(r * uRings);
    float rings = smoothstep(0.45, 0.49, ringFrac) - smoothstep(0.49, 0.53, ringFrac);
    rings *= step(r, 0.48);
    col += vec3(0.0, 0.4, 0.6) * rings * 0.7;

    float crosshair = smoothstep(0.003, 0.0, abs(uv.x)) * step(r, 0.48) +
                      smoothstep(0.003, 0.0, abs(uv.y)) * step(r, 0.48);
    col += vec3(0.0, 0.8, 1.0) * crosshair * 0.5;

    float diff = mod(theta - rot, TWO_PI);
    float sweep = exp(-uSweepFade * diff) * step(r, 0.48);
    col += vec3(0.0, 1.0, 0.9) * sweep;

    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

    for(int i=0; i<8; i++) {
        if (float(i) < uBlipCount) {
            float id = float(i) + 1.0;
            float bTheta = mod(id * 2.414, TWO_PI);
            float bDist = 0.15 + 0.05 * mod(id * 3.14, 2.5);
            vec2 bPos = vec2(bDist * cos(bTheta), bDist * sin(bTheta));
            float bDistPx = length(uv - bPos);
            float bFade = clamp((rot - bTheta), 0.0, TWO_PI);
            float blip = smoothstep(0.02, 0.005, bDistPx) * exp(-bFade * 1.5);
            col += vec3(1.0, 1.0, 1.0) * blip * (1.0 + audioBoost * 2.0);
        }
    }

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }

    gl_FragColor = vec4(col, alpha);
}

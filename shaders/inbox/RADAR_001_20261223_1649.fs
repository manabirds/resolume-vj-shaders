/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar Radar Sweep with Range Rings and Target Blips",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    return fract(p * (p + p));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = mod(atan(uv.y, uv.x) + TWO_PI, TWO_PI);

    float t = mod(TIME * uSpeed, 8.0) * TWO_PI / 8.0;
    float rot = mod(t * 1.5, TWO_PI);
    float highPulse = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);

    vec3 col = vec3(0.0);
    vec3 cyan = vec3(0.0, 0.9, 1.0);

    // Limit radar to circle
    if (r < 0.48) {
        // Concentric Rings
        float ringVal = fract(r * uRings);
        float ringLine = smoothstep(0.06, 0.0, abs(ringVal - 0.5) * 2.0 - 0.94);
        col += cyan * ringLine * 0.3;

        // Crosshair Lines
        float crossX = smoothstep(0.003, 0.0, abs(uv.x));
        float crossY = smoothstep(0.003, 0.0, abs(uv.y));
        col += cyan * (crossX + crossY) * 0.35;

        // Degree tick marks around outer border
        if (r > 0.44 && r < 0.47) {
            float ticks = step(0.7, sin(theta * 60.0));
            col += cyan * ticks * 0.5;
        }

        // Sweep Beam and Exponential Afterglow
        float angleDiff = mod(rot - theta + TWO_PI, TWO_PI);
        float beam = smoothstep(0.04, 0.0, angleDiff);
        float wake = exp(-uSweepFade * angleDiff);
        col += vec3(1.0) * beam * 1.2 + cyan * wake * 0.7;

        // Target Blips (max 8)
        for (int i = 0; i < 8; i++) {
            if (float(i) >= uBlipCount) continue;
            float fi = float(i);
            float blipR = 0.12 + 0.32 * hash11(fi * 17.13);
            float blipTheta = hash11(fi * 43.17) * TWO_PI;
            
            vec2 blipPos = vec2(cos(blipTheta), sin(blipTheta)) * blipR;
            float dBlip = length(uv - blipPos);

            // Flash right after sweep passes
            float diff = mod(rot - blipTheta + TWO_PI, TWO_PI);
            float blipFlash = exp(-diff * 3.5) * (1.0 + highPulse * 2.5);
            
            float blipShape = smoothstep(0.012, 0.0, dBlip);
            col += vec3(1.0, 0.9, 0.8) * blipShape * blipFlash * 2.0;
        }
    }

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}

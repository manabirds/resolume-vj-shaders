/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Cute candy pop shapes and sparkles",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "size", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gloss", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359
#define TWO_PI 6.28318530718

float dot2(in vec2 v) { return dot(v,v); }

float sdHeart(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot2(p - vec2(0.25, 0.75))) - sqrt(2.0)/4.0;
    return sqrt(min(dot2(p - vec2(0.00, 1.00)),
                    dot2(p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(in vec2 p, in float r, in float rf) {
    const vec2 k1 = vec2(0.809016994375, -0.587785252292);
    const vec2 k2 = vec2(-k1.x, k1.y);
    p.x = abs(p.x);
    p -= 2.0 * max(dot(k1, p), 0.0) * k1;
    p -= 2.0 * max(dot(k2, p), 0.0) * k2;
    p.x = abs(p.x);
    p.y -= r;
    vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0.0, 1.0);
    float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
    return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * TWO_PI / 8.0;
    float bPulse = (0.5 + 0.5 * cos(phase * TWO_PI)) * pulse * 0.2 + pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.3;

    vec3 finalCol = vec3(0.0);

    // 1. Center Candy Plump Heart
    vec2 pHeart = uv / (size * (1.0 + bPulse));
    pHeart.y += 0.08 + sin(t) * 0.05;
    float dH = sdHeart(pHeart * 2.8 + vec2(0.0, 0.5));
    if (dH < 0.25) {
        float inner = smoothstep(0.05, -0.05, dH);
        vec3 baseH = hsv2rgb(vec3(fract(0.95 + hueShift), 0.8, 1.0));
        // 2.5D specular shine
        vec2 specPos = pHeart + vec2(0.08, -0.12);
        float spec = exp(-length(specPos) * 12.0) * gloss * 1.5;
        float rim = smoothstep(0.15, -0.02, dH) * (1.0 - smoothstep(-0.02, -0.15, dH)) * 0.8;
        finalCol += (baseH * inner + vec3(1.0) * spec + vec3(1.0, 0.6, 0.9) * rim);
    }

    // 2. Orbiting 5-Point Candy Stars
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float ang = t + fi * (TWO_PI / 4.0);
        vec2 sPos = vec2(cos(ang) * 0.55, sin(ang * 2.0) * 0.25);
        vec2 pStar = (uv - sPos) / (size * 0.7);
        float rotS = -t * 1.5 + fi;
        mat2 rotM = mat2(cos(rotS), -sin(rotS), sin(rotS), cos(rotS));
        pStar = rotM * pStar;
        float dS = sdStar5(pStar * 4.0, 0.5, 0.5);
        if (dS < 0.2) {
            float fill = smoothstep(0.02, -0.02, dS);
            vec3 starCol = hsv2rgb(vec3(fract(0.12 + fi * 0.2 + hueShift), 0.85, 1.0));
            float starSpec = exp(-length(pStar + vec2(0.03, -0.03)) * 14.0) * gloss;
            finalCol += fill * starCol + starSpec * vec3(1.0);
        }
    }

    // 3. Twinkling 4-point Diamond Sparkles
    for (int j = 0; j < 6; j++) {
        float fj = float(j);
        float spPhase = t * 2.0 + fj * 1.7;
        vec2 spCenter = vec2(sin(fj * 2.3 + t * 0.5) * 0.7, cos(fj * 3.1 + t * 0.7) * 0.45);
        vec2 spP = uv - spCenter;
        float spark = max(0.0, 1.0 - pow(abs(spP.x * spP.y) * 4500.0, 0.25));
        spark *= (0.5 + 0.5 * sin(spPhase));
        finalCol += vec3(1.0, 0.9, 0.7) * spark * sparkleGlow * 1.2;
    }

    // Layer 3 Black Floor & Alpha Max
    float luma = dot(finalCol, vec3(0.299, 0.587, 0.114));
    finalCol *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalCol, alpha);
}

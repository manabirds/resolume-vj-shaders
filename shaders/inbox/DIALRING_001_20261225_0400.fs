/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic concentric glowing HUD chronograph dial rings framing a clean pitch-black center circle logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float loopProgress = mod(TIME * uSpeed * 0.1, 1.0);
    float t = loopProgress * 6.2831853;
    float dir = (uDirection >= 0.0) ? 1.0 : -1.0;
    
    vec3 col = vec3(0.0);
    
    if (r >= uCenterGap) {
        for (int i = 1; i <= 8; i++) {
            if (float(i) > uRingCount) continue;
            float ringR = uCenterGap + float(i) * 0.12;
            float ringWidth = 0.008;
            float d = abs(r - ringR) - ringWidth;
            float aa = max(fwidth(d), 1e-4);
            float ringMask = 1.0 - smoothstep(0.0, aa * 2.0, d);
            
            float angleStep = 6.2831853 / uTickDensity;
            float tick = abs(mod(theta + t * dir * float(i), angleStep) - angleStep * 0.5);
            float tickMask = smoothstep(0.015, 0.02, tick);
            
            float audioBoost = 1.0 + shapeAudio(uAudioLow) * 2.5 * (1.0 - float(i)/10.0);
            vec3 ringColor = mix(vec3(0.1, 0.7, 1.0), vec3(0.8, 0.9, 1.0), float(i) / 8.0);
            
            col += ringColor * ringMask * tickMask * audioBoost * uGlow;
        }
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}

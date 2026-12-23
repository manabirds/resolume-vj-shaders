/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar radar sweep with concentric range rings", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x) + 3.14159265;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    
    // Rings
    float ringField = abs(sin(r * uRings * 3.14159));
    float rings = smoothstep(0.05, 0.0, ringField) * step(r, 0.8);
    col += vec3(0.0, 0.8, 0.4) * rings;
    
    // Sweep beam
    float sweepAngle = mod(theta - t, 6.28318);
    float sweep = exp(-uSweepFade * sweepAngle) * step(r, 0.8);
    col += vec3(0.2, 1.0, 0.6) * sweep;
    
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 8; i++) {
        if (float(i) < uBlipCount) {
            float id = float(i);
            float blipAngle = id * 0.8;
            float blipDist = 0.3 + mod(id * 0.15, 0.4);
            vec2 blipPos = vec2(cos(blipAngle), sin(blipAngle)) * blipDist;
            float d = length(uv - blipPos);
            float blip = smoothstep(0.03, 0.0, d) * (1.0 + audioBoost * 2.0);
            col += vec3(1.0, 1.0, 1.0) * blip;
        }
    }
    
    col = smoothstep(0.02, 0.08, col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

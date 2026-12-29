/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar radar sweep beam with concentric range rings and target blips.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float rot = t * 6.2831853;
    
    vec3 col = vec3(0.0);
    
    // Concentric rings
    float ring = abs(fract(r * uRings - 0.5) - 0.5) / fwidth(r * uRings);
    float ringMask = step(r, 0.5) * (1.0 - smoothstep(0.48, 0.5, r));
    col += vec3(0.0, 0.4, 0.6) * (1.0 - min(ring * 0.1, 1.0)) * ringMask * 0.5;
    
    // Crosshairs
    float cross = step(abs(uv.x), 0.002) + step(abs(uv.y), 0.002);
    col += vec3(0.1, 0.5, 0.7) * cross * ringMask;
    
    // Sweep beam
    float dTheta = mod(theta - rot, 6.2831853);
    float sweep = exp(-uSweepFade * dTheta) * step(r, 0.5);
    col += vec3(0.2, 0.9, 1.0) * sweep;
    
    // Blips
    float audioHi = shapeAudio(uAudioHigh);
    const int MAX_BLIPS = 8;
    for (int i = 0; i < MAX_BLIPS; i++) {
        if (float(i) >= uBlipCount) continue;
        float fi = float(i) + 1.0;
        float blipAngle = fract(sin(fi * 45.1) * 6.28) * 3.1415;
        float blipDist = 0.1 + 0.3 * fract(cos(fi * 89.2));
        vec2 blipPos = vec2(cos(blipAngle), sin(blipAngle)) * blipDist;
        
        float bd = length(uv - blipPos);
        float blipFade = step(abs(mod(theta - rot + 3.1415, 6.2831853) - mod(blipAngle - rot + 3.1415, 6.2831853)), 0.2);
        float blip = smoothstep(0.02, 0.005, bd) * blipFade * (1.0 + 2.0 * audioHi);
        col += vec3(1.0, 1.0, 1.0) * blip;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

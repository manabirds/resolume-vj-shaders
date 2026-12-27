/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A symmetrical wall of vertical architectural LED light tubes frames a wide center logo protection gap while light pulses glide smoothly up and down.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.2, "MAX": 0.8 }, { "NAME": "uDirection", "TYPE": "bool", "DEFAULT": true }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float dir = uDirection ? 1.0 : -1.0;
    
    float cellX = floor(uv.x * uTubeCount + 0.5) / uTubeCount;
    float fx = fract(uv.x * uTubeCount + 0.5) - 0.5;
    
    vec3 col = vec3(0.0);
    if (abs(uv.x) > uCenterGap * 0.5) {
        float tubeDist = abs(fx);
        float line = smoothstep(0.04, 0.0, tubeDist);
        
        float pulsePos = mod(t * dir + cellX * 6.28, 6.2831853);
        float seg = smoothstep(uSegLen, 0.0, abs(mod(uv.y + pulsePos, 1.0) - 0.5));
        
        vec3 tubeCol = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.3, 0.9), abs(cellX));
        col += tubeCol * line * seg * (1.0 + shapeAudio(uAudioLow) * 2.0) * uGlow;
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

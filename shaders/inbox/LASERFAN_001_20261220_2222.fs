/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric upward laser beam fans from bottom-edge emitters with audio flashes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv;
    p.y += 0.5;
    
    vec3 col = vec3(0.0);
    float ax = abs(uv.x);
    
    for(int i = 0; i < 4; i++) {
        if (float(i) * 2.0 < uEmitterCount) {
            float emitterX = (float(i) + 0.5) * 0.12;
            vec2 emitterPos = vec2(emitterX, -0.5);
            vec2 dir = p - emitterPos;
            float dist = length(dir);
            float angle = atan(dir.x, dir.y);
            
            float swing = sin(t * 1.5 + float(i)) * uFanSpread;
            float beamPattern = abs(sin(angle * uBeamDensity + swing));
            beamPattern = pow(beamPattern, 4.0);
            
            float intensity = smoothstep(0.4, 0.0, beamPattern) / (dist + 0.2);
            
            vec3 beamColor = mix(vec3(0.0, 1.0, 0.8), vec3(0.9, 0.2, 1.0), float(i) / 4.0);
            if (i == 0) beamColor = vec3(1.0, 1.0, 1.0);
            
            col += beamColor * intensity * 0.4;
        }
    }
    
    float flash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 1.2;
    col += vec3(0.0, 0.8, 1.0) * flash * (1.0 - abs(uv.y));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

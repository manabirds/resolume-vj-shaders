/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric upward laser beam fans from bottom-edge emitters with audio high reactivity.", "CREDIT": "Expert VJ", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= 2.0;
    
    float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.78539816;
    float high = shapeAudio(uAudioHigh);
    
    vec2 auv = vec2(abs(uv.x), uv.y);
    vec3 col = vec3(0.0);
    
    const int MAX_EMITTERS = 4;
    for(int i = 0; i < MAX_EMITTERS; i++) {
        if(float(i) * 2.0 >= uEmitterCount) continue;
        float emitterX = 0.2 + float(i) * 0.3;
        vec2 pos = auv - vec2(emitterX, -1.0);
        float r = length(pos);
        float theta = atan(pos.x, pos.y);
        
        float fan = pow(abs(sin(theta * uBeamDensity + t * 2.0)), 20.0) * uFanSpread;
        col += vec3(0.0, 1.0, 0.9) * (fan / (r + 0.1)) * (1.0 + high * 2.0);
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

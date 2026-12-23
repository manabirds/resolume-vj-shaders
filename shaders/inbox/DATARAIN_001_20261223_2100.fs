/*{ "ISFVSN": "2.0", "TYPE": "AUTOMATIC", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural digital data rain without font textures.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 }, { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash11(float p) {
    p = fract(p * .1031);
    p *= p + 33.33;
    return fract((p + p) * p);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float colID = floor((uv.x + 0.5) * uColumns);
    float randCol = hash11(colID + 1.1);
    
    vec3 col = vec3(0.0);
    
    if (randCol < uDensity) {
        float speedMult = 1.0 + randCol * 2.0;
        float yPos = uv.y - TIME * uSpeed * speedMult * 0.2;
        float cellY = fract(yPos * 10.0);
        float dropSeq = fract(yPos);
        
        float headDist = abs(dropSeq - 0.8);
        float tail = smoothstep(0.0, uTailLength, 0.8 - dropSeq);
        
        if (dropSeq < 0.8 && dropSeq > (0.8 - uTailLength)) {
            float cellGrid = step(0.3, fract(uv.y * 40.0 + randCol * 10.0));
            vec3 rainCol = mix(vec3(0.0, 0.8, 0.4), vec3(0.0, 1.0, 0.9), tail);
            if (headDist < 0.05) rainCol = vec3(1.0);
            
            col += rainCol * cellGrid * tail * (1.0 + audioBoost * 1.5);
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

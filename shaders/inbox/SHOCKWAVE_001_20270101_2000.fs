/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multiplexed energy rings expand rapidly from the core, splitting white light into distinct chromatic shock fronts.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float audioBoost = 1.0 + shapeAudio(uAudioLow) * 2.0;
    
    vec3 col = vec3(0.0);
    int maxWaves = int(uWaves + 0.5);
    
    for(int i = 0; i < 4; i++) {
        if(float(i) >= float(maxWaves)) break;
        float fi = float(i);
        float waveRadius = fract(t * 0.3 + fi * 0.33) * 1.5;
        float noise = sin(theta * 12.0 + fi + t) * uJaggedness;
        
        float dr = abs(r - (waveRadius + noise));
        float dg = abs(r - (waveRadius + noise + uDispersion));
        float db = abs(r - (waveRadius + noise + uDispersion * 2.0));
        
        vec3 ring = vec3(
            smoothstep(0.04, 0.0, dr),
            smoothstep(0.04, 0.0, dg),
            smoothstep(0.04, 0.0, db)
        );
        
        col += ring * (1.0 - waveRadius / 1.5) * audioBoost;
    }
    
    col = col / (1.0 + col);
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}

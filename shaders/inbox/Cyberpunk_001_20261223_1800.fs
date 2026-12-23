/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric EDM festival laser fans and volumetric neon glow.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
precision mediump float;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.4, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = vec2(abs(uv.x), uv.y);
    float a = atan(p.y + 0.5, p.x);
    
    vec3 col = vec3(0.0);
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) < uBeamCount) {
            float fi = float(i);
            float angleTarget = (fi / uBeamCount) * 1.57 + sin(t + fi * 0.3) * 0.2 * uSpread;
            float beamDist = abs(a - angleTarget);
            
            float intensity = (0.005 / (beamDist + 0.001)) * (1.0 + audioBoost * 1.5);
            vec3 beamCol = mix(vec3(1.0, 0.0, 0.5), vec3(0.0, 0.9, 1.0), fi / uBeamCount);
            
            col += beamCol * intensity * smoothstep(1.0, 0.0, length(uv));
        }
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, max(col.b)), 0.0), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}

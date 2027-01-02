/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking glowing strand coils twist upward in a double-helix formation, linked by pulsed horizontal energy rungs.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.1, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float y1 = sin(uv.y * uTwist + t);
    float y2 = -y1;
    
    float d1 = abs(uv.x - y1 * 0.3);
    float d2 = abs(uv.x - y2 * 0.3);
    
    float rungs = step(0.85, fract(uv.y * uRungFreq + t * 0.5)) * step(abs(uv.x), abs(y1 * 0.3));
    
    float b1 = uGlow / max(d1, 1e-4);
    float b2 = uGlow / max(d2, 1e-4);
    float br = uGlow * 2.0 / max(abs(y1 - y2), 1e-4) * rungs;
    
    vec3 col = vec3(0.0, 1.0, 0.9) * b1 + vec3(0.9, 0.1, 0.9) * b2 + vec3(1.0) * br;
    col *= (1.0 + audioBoost);
    
    col = col / (1.0 + col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, lum);
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}

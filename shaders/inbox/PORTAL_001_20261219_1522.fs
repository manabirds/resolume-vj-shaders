/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite polygonal neon portal overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float polygonSDF(vec2 p, float n) {
    float a = atan(p.x, p.y) + 3.14159265;
    float b = 6.2831853 / n;
    return cos(floor(0.5 + a / b) * b - a) * length(p);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for(int i = 0; i < 12; i++) {
        float fi = float(i) / 12.0;
        float scale = exp(-fract(fi - t * 0.2) * 3.0) * (1.0 + audioBoost * 0.5);
        
        float angle = fi * uTwist + t;
        float c = cos(angle), s = sin(angle);
        mat2 rot = mat2(c, -s, s, c);
        
        vec2 p = rot * uv * scale;
        float d = polygonSDF(p, uSides) - 0.4;
        
        float frame = smoothstep(uFrameWidth, 0.0, abs(d));
        vec3 layerCol = vec3(0.0, 0.8 + 0.2 * sin(fi * 6.28 + hueShift * 6.28), 1.0);
        col += layerCol * frame * (1.0 - fi);
    }
    
    col = col / (col + vec3(1.0));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

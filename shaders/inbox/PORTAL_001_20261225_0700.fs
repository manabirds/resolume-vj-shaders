/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite-mirror polygonal neon portal with audio zoom/flash.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float polySDF(vec2 p, float n) {
    float a = atan(p.x, p.y) + 3.14159265;
    float b = 6.2831853 / n;
    return cos(floor(0.5 + a / b) * b - a) * length(p);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioB = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for(int i = 0; i < 10; i++) {
        float fi = float(i);
        float scaleFactor = exp(-fract(fi / 10.0 - t * 0.5) * 3.0);
        
        float angle = fi * uTwist + t;
        float cs = cos(angle), sn = sin(angle);
        mat2 rot = mat2(cs, -sn, sn, cs);
        
        vec2 p = rot * uv * (1.0 / scaleFactor);
        float d = abs(polySDF(p, uSides) - 0.5);
        
        float glow = smoothstep(uFrameWidth, 0.0, d) * scaleFactor;
        col += vec3(0.1, 0.7, 1.0) * glow * (1.0 + audioB * 2.0);
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite polygon portal with twist rotation and neon glow overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float polygonSDF(vec2 p, float n) {
    float a = atan(p.x, p.y) + 3.14159265;
    float r = 6.2831853 / n;
    float d = cos(floor(0.5 + a / r) * r - a) * length(p);
    return d;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float depth = 3.0;
    
    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float scaleFactor = exp(-fract(fi / 12.0 - loopProgress) * depth);
        
        float angle = uTwist * fi + t;
        float cs = cos(angle), sn = sin(angle);
        mat2 rot = mat2(cs, -sn, sn, cs);
        vec2 p = rot * uv * scaleFactor;
        
        float d = abs(polygonSDF(p, floor(uSides)) - (0.3 + audioBoost * 0.1));
        float glow = smoothstep(uFrameWidth, 0.0, d);
        
        vec3 tint = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), sin(fi * 0.5 + t) * 0.5 + 0.5);
        col += tint * glow * scaleFactor;
    }
    
    col = col / (col + vec3(1.0));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}

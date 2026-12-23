/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite-mirror polygonal neon portal with twist rotation and dark center void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const int MAX_FRAMES = 12;

float polySDF(vec2 p, float sides) {
    float a = atan(p.x, p.y) + 3.14159265;
    float segment = 6.2831853 / sides;
    a = mod(a, segment) - segment * 0.5;
    return length(p) * cos(a);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < MAX_FRAMES; i++) {
        float fi = float(i);
        float scale = exp(-fract(fi / 12.0 - loopProgress) * 3.0);
        
        float angle = fi * uTwist + t;
        float c = cos(angle), s = sin(angle);
        vec2 p = mat2(c, -s, s, c) * uv;
        
        float d = polySDF(p, uSides) * scale;
        float ring = smoothstep(uFrameWidth, 0.0, abs(d - 0.4));
        
        vec3 frameColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), fi / 12.0);
        col += frameColor * ring * (1.0 + kick * 2.0);
    }
    
    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}

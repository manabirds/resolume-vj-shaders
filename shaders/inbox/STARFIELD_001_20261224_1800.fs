/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial comet trails flying outward from central safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(n) {
    return fract(sin(n) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float safeMask = step(uSpread, r);
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 3; i++) {
        float fi = float(i) + 1.0;
        float cellTheta = floor(theta * 10.0 * uDensity * fi) / (10.0 * uDensity * fi);
        float rand = fract(sin(cellTheta * 12.9898 + fi * 78.233) * 43758.5453);
        
        float dist = fract(rand * 10.0 - t * (0.5 + rand * 0.5) * (1.0 + audioP));
        float trail = smoothstep(uTrailLength, 0.0, abs(r - dist));
        trail *= step(dist, r);
        
        vec3 tint = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + rand));
        col += tint * trail * (2.0 - dist);
    }
    
    col *= safeMask;
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sparse architectural scaffolds of hollow isometric cubic trusses ripple across skewed oblique lanes, dropping out selected cells to carve rhythmic breathing voids across pitch darkness." }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed * uDirection, 8.0) * 0.78539816;
    
    vec2 gridUV = uv * uCellDensity;
    vec2 id = floor(gridUV);
    vec2 f = fract(gridUV) - 0.5;
    
    float cellHash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
    vec3 col = vec3(0.0);
    
    if (cellHash > uFillDropout) {
        float dBox = max(abs(f.x), abs(f.y));
        float boxLine = smoothstep(0.48, 0.45, dBox) - smoothstep(0.38, 0.35, dBox);
        
        float wave = sin(dot(uv, vec2(0.7, 0.7)) * 3.0 - t);
        float waveMask = smoothstep(1.0 - uWaveWidth, 1.0, wave);
        
        vec3 boxCol = mix(vec3(0.2, 0.7, 1.0), vec3(0.8, 0.2, 0.9), cellHash);
        col += boxLine * waveMask * boxCol * uGlow * (1.0 + 1.5 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

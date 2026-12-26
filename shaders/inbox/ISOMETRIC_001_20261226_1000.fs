/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An oblique traveling phase wave lifts and rotates nested hollow axonometric wireframe cubes along a sparse diagonal array suspended inside pure pitch-black void. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 0.9 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * uDirection, 8.0);
    
    vec2 grid = uv * uCellDensity;
    vec2 fGrid = fract(grid) - 0.5;
    vec2 id = floor(grid);
    
    float hash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
    vec3 col = vec3(0.0);
    
    if (hash > uFillDropout) {
        float box = max(abs(fGrid.x), abs(fGrid.y));
        float edge = abs(box - 0.4) / max(fwidth(box), 1e-4);
        float wave = sin(id.x * 0.5 + id.y * 0.5 + t * 2.0);
        
        if (wave > (1.0 - uWaveWidth * 2.0)) {
            col += vec3(0.2, 0.8, 1.0) * smoothstep(1.5, 0.0, edge) * uGlow;
        }
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

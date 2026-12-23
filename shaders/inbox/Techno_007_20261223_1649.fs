/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "CATEGORIES": [ "Techno", "Industrial" ], "DESCRIPTION": "Brutalist industrial structure and heavy metal blast gates for Layer 4.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 grid = abs(fract(uv * uDensity + vec2(0.0, t * 0.2)) - 0.5);
    float line = smoothstep(0.05, 0.0, min(grid.x, grid.y));
    
    float r = length(uv);
    float portal = smoothstep(0.6, 0.2, r) * smoothstep(0.1, 0.3, r);
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.15, 0.2) * (1.0 - r * 0.7);
    col += vec3(0.0, 0.7, 1.0) * line * portal * uGlow;
    col += vec3(1.0, 0.2, 0.4) * (1.0 - portal) * audio * 1.5;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

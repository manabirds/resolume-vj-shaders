/*{
"ISFVSN": "2.0",
"DESCRIPTION": "Techno industrial brutalist metal gates and neon structural elements.",
"TYPE": "ISSUE",
"INPUTS": [
{"NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0},
{"NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0},
{"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0}
]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    vec2 grid = abs(fract(uv * uScale + vec2(0.0, t)) - 0.5);
    float line = max(grid.x, grid.y);
    
    float border = smoothstep(0.45, 0.48, line);
    vec3 col = mix(vec3(0.1, 0.12, 0.15), vec3(0.0, 0.9, 0.7), border) * uGlow;
    
    gl_FragColor = vec4(col, 1.0);
}

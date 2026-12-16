/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "metalRefl", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    vec2 grid = abs(fract(uv + vec2(t * 0.1, 0.0)) - 0.5);
    float line = max(grid.x, grid.y);
    
    float structure = smoothstep(0.45, 0.48, line);
    
    vec3 col = vec3(0.1, 0.12, 0.15) * (1.0 - structure);
    col += vec3(1.0, 0.2, 0.1) * structure * metalRefl;
    
    col *= (1.0 + audioBass * 0.6);
    gl_FragColor = vec4(col, 1.0);
}

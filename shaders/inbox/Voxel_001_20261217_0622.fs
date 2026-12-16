/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    vec2 grid = fract(uv) - 0.5;
    vec2 id = floor(uv);
    
    float h = sin(id.x * 0.5 + t) * cos(id.y * 0.5 + t);
    
    float d = max(abs(grid.x), abs(grid.y));
    float box = smoothstep(0.45, 0.4, d);
    float edge = smoothstep(0.4, 0.35, d);
    
    vec3 col = vec3(0.0);
    vec3 neon = vec3(0.0, 0.85, 1.0) * (0.5 + 0.5 * sin(id.x + id.y + t));
    
    col += neon * (edge - box) * (1.0 + h + audioBass * 1.5);
    col += vec3(0.02, 0.02, 0.05) * box;
    
    col *= glow;
    gl_FragColor = vec4(col, 1.0);
}

/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    for (float i = 1.0; i < 4.0; i++) {
        uv.x += sin(uv.y + t * i) / i + cos(t * 0.5);
        uv.y += cos(uv.x - t * i) / i + sin(t * 0.5);
    }
    
    vec3 col = vec3(
        sin(uv.x + hueShift * 6.28), 
        cos(uv.y + hueShift * 6.28), 
        sin(uv.x + uv.y + t)
    ) * 0.5 + 0.5;
    
    col *= (1.0 + audioBass * 0.5);
    gl_FragColor = vec4(col, 1.0);
}

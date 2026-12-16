/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 15.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * speed, 8.0);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float z = fract(1.0 / (r + 0.05) - t * 0.5);
    float gate = abs(sin(a * 4.0 + t));
    
    float intensity = smoothstep(0.4, 0.5, gate) * smoothstep(0.0, 0.2, r);
    
    vec3 col = vec3(1.0, 0.0, 0.8) * intensity * z;
    col += vec3(0.0, 0.9, 1.0) * (1.0 - z) * gate;
    
    col *= (1.0 + audioBass * 1.2);
    col *= glow;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

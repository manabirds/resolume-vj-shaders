/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.8, 1.0] } ] }*/
void main() {
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float segments = complexity;
    a = mod(a + t * 0.2, 6.2831853 / segments) - (3.1415926 / segments);
    vec2 q = vec2(cos(a), sin(a)) * r;
    
    float d = abs(q.x - 0.3) + abs(q.y) - (0.15 + 0.05 * sin(r * 10.0 - t));
    float pattern = smoothstep(0.02, 0.0, abs(d) - 0.01);
    pattern += smoothstep(0.05, 0.0, abs(r - (0.2 + 0.1 * cos(t))));
    
    vec3 col = accentColor.rgb * pattern * glowIntensity;
    col += vec3(0.2, 0.6, 1.0) * smoothstep(0.5, 0.0, r) * 0.4;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

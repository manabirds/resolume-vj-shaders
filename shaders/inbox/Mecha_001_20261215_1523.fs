/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.1, 1.0] } ] }*/
void main() {
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float gear = cos(a * gearTeeth + t * 2.0) * 0.1 + 0.3;
    float gearMask = smoothstep(gear + 0.02, gear, r) - smoothstep(gear, gear - 0.02, r);
    
    float core = smoothstep(0.25, 0.0, r);
    float plasma = sin(r * 20.0 - t * 4.0) * 0.5 + 0.5;
    
    vec3 col = coreColor.rgb * plasma * core * coreGlow;
    col += vec3(0.5, 0.6, 0.7) * gearMask * (1.5 - r);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

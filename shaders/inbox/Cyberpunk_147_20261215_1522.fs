/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
void main() {
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float z = 0.2 / r + t * tunnelDepth;
    float dz = fract(z);
    
    float gate = abs(sin(a * 4.0)) * 0.5 + 0.5;
    float ring = smoothstep(0.1, 0.05, abs(fract(z) - 0.5));
    
    vec3 col = neonColor.rgb * ring * gate * (1.5 - r) * glow;
    col += vec3(1.0, 0.0, 0.5) * smoothstep(0.8, 0.0, r) * 0.3;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

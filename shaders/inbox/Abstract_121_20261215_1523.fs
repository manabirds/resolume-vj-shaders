/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "auroraColor", "TYPE": "color", "DEFAULT": [0.2, 1.0, 0.5, 1.0] } ] }*/
void main() {
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    float r = length(p);
    float a = atan(p.y, p.x) + r * vortexTwist - t;
    
    float wave = sin(a * 3.0 + sin(r * 5.0 - t)) * 0.5 + 0.5;
    float wave2 = cos(a * 4.0 - cos(r * 4.0 + t)) * 0.5 + 0.5;
    
    vec3 col = auroraColor.rgb * wave * saturation;
    col += vec3(0.8, 0.1, 0.9) * wave2 * (1.0 - r);
    col *= smoothstep(1.0, 0.2, r);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "High-saturation fluid ribbons swirl inward through recursive domain-warped turbulence, creating a vivid full-frame psychedelic plasma vortex with stark color contrasts.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float noise(vec2 p) {
    return sin(p.x) * cos(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.4, 8.0) / 8.0 * 6.2831853;
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.0);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    vec2 p = uv;
    for(int i = 0; i < 3; i++) {
        p += rot(t * 0.5 + float(i)) * p * uSwirl + vec2(sin(t + r * 4.0), cos(t - r * 4.0)) * 0.2;
    }
    
    float f = sin(p.x * 4.0 + t) + cos(p.y * 4.0 - t);
    
    vec3 col = vec3(0.5 + 0.5 * cos(f + hueShift * 6.28 + vec3(0.0, 2.0, 4.0)));
    col += vec3(0.2, 0.6, 1.0) * bass * (1.0 - smoothstep(0.0, 1.0, r));
    
    gl_FragColor = vec4(col, 1.0);
}

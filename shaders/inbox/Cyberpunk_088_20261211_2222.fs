/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    float z = 1.0 / (r + 0.05) + t * 2.0 * tunnelDensity;
    float id = floor(z);
    float f = fract(z);
    
    float gate = abs(sin(a * 4.0 + id));
    float lineMask = smoothstep(0.85, 0.95, gate) * smoothstep(0.1, 0.3, r);
    
    vec3 baseCol = primaryColor.rgb;
    baseCol = hsv2rgb(fract(rgb2hsv(baseCol) + vec3(hueShift + id * 0.05, 0.0, 0.0)));
    
    col += baseCol * lineMask * (1.5 + beat * 1.0) / (r + 0.2);
    
    // Laser beams
    float lasers = sin(a * 8.0 - t * 4.0) * 0.5 + 0.5;
    col += vec3(1.0, 0.1, 0.5) * pow(lasers, 4.0) * smoothstep(0.5, 0.0, r) * (1.0 + audioBass * 2.0);
    
    col *= glow;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

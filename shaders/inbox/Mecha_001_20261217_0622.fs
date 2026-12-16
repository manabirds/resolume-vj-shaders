/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/
mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Counter-rotating gears & reactor rings
    float gear1 = abs(sin(a * 8.0 + t)) * 0.15 + 0.3;
    float d1 = abs(r - gear1);
    float m1 = smoothstep(0.02, 0.0, d1);
    
    vec2 uv2 = rot(t * 0.5) * uv;
    float gear2 = abs(cos(atan(uv2.y, uv2.x) * 12.0 - t * 2.0)) * 0.1 + 0.5;
    float d2 = abs(length(uv2) - gear2);
    float m2 = smoothstep(0.015, 0.0, d2);
    
    float core = smoothstep(0.25, 0.05, r) * (0.8 + 0.2 * sin(t * 4.0));
    
    vec3 baseCol = primaryColor.rgb;
    vec3 col = vec3(0.0);
    col += baseCol * m1 * 1.5;
    col += vec3(1.0, 0.3, 0.6) * m2 * 1.5;
    col += vec3(0.1, 0.9, 1.0) * core * 2.0;
    
    // Audio pulse
    col *= (1.0 + audioBass * 0.8);
    col *= glow;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

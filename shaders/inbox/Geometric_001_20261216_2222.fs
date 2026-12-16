/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] } ] }*/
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
    
    float t = mod(TIME * speed * 0.5, 8.0) * (6.2831853 / 8.0);
    float audioBoost = 1.0 + audioBass * 0.5;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float segments = floor(complexity);
    float sector = 6.2831853 / segments;
    a = mod(a, sector) - sector * 0.5;
    vec2 p = vec2(cos(a), sin(a)) * r;
    
    p *= rot(t * 0.5);
    
    float d = 0.0;
    for(int i = 1; i < 4; i++) {
        float fi = float(i);
        vec2 q = p * fi - vec2(sin(t + fi), cos(t - fi));
        float shape = abs(q.x) + abs(q.y) - (0.4 / fi) * audioBoost;
        d += smoothstep(0.04, 0.0, abs(shape));
    }
    
    float ring = sin(r * 20.0 - t * 4.0);
    float tunnelMask = smoothstep(1.5, 0.2, r);
    
    vec3 baseCol = primaryColor.rgb;
    float h = fract(hueShift + r * 0.2 + t * 0.1);
    vec3 dynCol = hsv2rgb(vec3(h, 0.8, 1.0));
    
    vec3 col = mix(baseCol, dynCol, 0.5) * (d + abs(ring) * 0.3) * tunnelMask * glowIntensity;
    col += vec3(0.1, 0.4, 0.8) * (1.0 - smoothstep(0.0, 0.8, r)) * audioBoost;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

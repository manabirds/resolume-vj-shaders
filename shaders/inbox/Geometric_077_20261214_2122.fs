/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "mandalaColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.4, 8.0) * (6.2831853 / 8.0);
    
    float rot = t * 0.5;
    mat2 rotMat = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    vec2 p = rotMat * uv;
    
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float segment = 6.2831853 / symmetry;
    a = mod(a, segment) - segment * 0.5;
    vec2 q = vec2(cos(a), sin(a)) * r;
    
    float audioPulse = 1.0 + audioMed * 0.6 + audioBass * 0.4;
    
    vec3 col = vec3(0.0);
    float pattern = 0.0;
    
    for(float i = 1.0; i <= 5.0; i++) {
        float fi = i;
        vec2 q2 = q * (fi + complexity * 0.5);
        float d = length(q2 - vec2(0.5 + 0.2 * sin(t + fi), 0.0));
        float ring = abs(sin(d * 10.0 - t * 2.0));
        float w = smoothstep(0.15, 0.0, ring) / (fi * 0.5 + 0.5);
        pattern += w;
        
        vec3 colCycle = hsv2rgb(vec3(fract(fi * 0.15 + t * 0.1 + hueShift), 0.8, 1.0));
        col += colCycle * w * audioPulse;
    }
    
    float centerRing = smoothstep(0.4, 0.38, r) - smoothstep(0.38, 0.36, r);
    col += mandalaColor.rgb * centerRing * audioPulse * 1.5;
    
    col *= glowIntensity;
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

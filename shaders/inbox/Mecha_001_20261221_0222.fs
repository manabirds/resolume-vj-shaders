/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }, { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.4, 1.0] } ] }*/
mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = 1.0 + audioBass * 0.5;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float gear1 = abs(fract((a * complexity + t) / 6.2831853) - 0.5);
    float ring1 = smoothstep(0.35, 0.37, r) - smoothstep(0.38, 0.4, r);
    float pattern1 = ring1 * step(0.2, gear1);
    
    float gear2 = abs(fract((a * (complexity * 1.5) - t * 1.5) / 6.2831853) - 0.5);
    float ring2 = smoothstep(0.22, 0.24, r) - smoothstep(0.25, 0.27, r);
    float pattern2 = ring2 * step(0.3, gear2);
    
    vec2 uvRot = rot(t * 0.5) * uv;
    float core = smoothstep(0.15, 0.0, length(uvRot));
    
    vec3 col = vec3(0.0);
    col += primaryColor.rgb * pattern1 * 2.0 * glowIntensity;
    col += secondaryColor.rgb * pattern2 * 2.5 * glowIntensity;
    col += vec3(1.0, 0.6, 0.2) * core * (1.5 + audioBoost);
    
    float laserReticle = smoothstep(0.48, 0.49, r) - smoothstep(0.49, 0.5, r);
    laserReticle *= step(0.7, sin(a * 8.0 + t * 4.0));
    col += primaryColor.rgb * laserReticle * 1.5;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }, { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.5, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.5, 8.0) * (6.2831853 / 8.0);
    
    vec2 p = uv * (2.0 + 1.5 * sin(t));
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float audioBoost = 1.0 + audioBass * 0.8 + audioVolume * 0.4;
    
    vec3 col = vec3(0.0);
    float gates = 0.0;
    
    for (float i = 0.0; i < 4.0; i++) {
        float fi = i + 1.0;
        float z = mod(fi * 1.5 - TIME * speed * 1.2, 6.0);
        float sz = 1.0 / (z + 0.1);
        vec2 gp = p * sz;
        
        float d = abs(max(abs(gp.x), abs(gp.y)) - (1.5 + 0.2 * sin(t * 2.0 + fi)));
        float w = smoothstep(0.05 * sz, 0.0, d) * sz * audioBoost;
        
        vec3 colMix = mix(primaryColor.rgb, secondaryColor.rgb, sin(fi + t + hueShift * 3.14) * 0.5 + 0.5);
        gates += w;
        col += colMix * w * glowIntensity;
    }
    
    float centerGlow = smoothstep(0.6, 0.0, r) * 0.5 * audioBoost;
    col += primaryColor.rgb * centerGlow * glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

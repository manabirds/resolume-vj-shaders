/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "coreSize", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "gearCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulseRate", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.6, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.xy);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float ct = cos(t);
    float st = sin(t);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float gear = abs(cos(a * gearCount + t * 2.0)) * 0.15 + 0.35;
    float ringMask = smoothstep(gear + 0.05, gear, r) * smoothstep(0.1, 0.15, r);
    
    float coreDist = length(uv);
    float pulse = 0.5 + 0.5 * sin(t * 4.0 * pulseRate + phase * 6.2831853);
    float core = 0.05 / (coreDist * coreDist * coreSize);
    core *= (1.0 + audioBass * 1.5);
    
    vec3 baseCol = hsv2rgb(vec3(hueShift + r * 0.2, 0.8, 1.0)) * primaryColor.rgb;
    vec3 col = baseCol * ringMask * 2.0 + vec3(0.1, 0.8, 1.0) * core * specularGlow;
    
    float lineGrid = step(0.98, abs(sin(a * 16.0))) * step(0.2, r) * step(r, 0.5);
    col += vec3(0.5, 1.0, 0.8) * lineGrid * 0.8;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

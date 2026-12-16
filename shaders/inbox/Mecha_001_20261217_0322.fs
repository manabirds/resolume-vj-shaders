/*{ "ISFVSN": "2.0", "TYPE": "RENDERER", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uBladeCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float bladeAngle = a + t * 0.5;
    float blade = abs(sin(bladeAngle * uBladeCount));
    blade = smoothstep(0.0, 0.4, blade);
    
    float ring1 = smoothstep(0.35, 0.38, r) - smoothstep(0.42, 0.45, r);
    float ring2 = smoothstep(0.55, 0.57, r) - smoothstep(0.60, 0.62, r);
    
    float core = 1.5 - r * 3.0;
    core = clamp(core, 0.0, 1.0);
    
    vec3 colCore = hsv2rgb(vec3(hueShift, 0.9, 1.0)) * core * (1.0 + 0.5 * sin(t * 2.0));
    vec3 colRing = hsv2rgb(vec3(hueShift + 0.15, 0.8, 0.9)) * (ring1 + ring2);
    vec3 colBlade = hsv2rgb(vec3(hueShift - 0.15, 0.7, 0.8)) * blade * smoothstep(0.7, 0.2, r);
    
    vec3 col = (colCore + colRing + colBlade) * uGlow;
    
    gl_FragColor = vec4(col, 1.0);
}

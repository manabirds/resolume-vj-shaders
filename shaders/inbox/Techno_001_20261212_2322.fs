/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "roughness", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    
    vec2 gv = fract(uv * gridScale + vec2(sin(t), cos(t)) * 0.2) - 0.5;
    float d = min(abs(gv.x), abs(gv.y));
    
    float panel = smoothstep(0.48, 0.5, max(abs(gv.x), abs(gv.y)));
    float wire = 1.0 - smoothstep(0.0, 0.05 + roughness * 0.05, d);
    
    float r = length(uv);
    float centerSafe = smoothstep(0.2, 0.5, r);
    
    vec3 metalCol = vec3(0.15, 0.18, 0.22);
    vec3 neonCol = mix(primaryColor.rgb, hsv2rgb(vec3(hueShift, 0.9, 1.0)), 0.5);
    
    vec3 finalColor = metalCol * (1.0 - panel * 0.5);
    finalColor += neonCol * wire * centerSafe * (1.0 + beat * audioHigh * 1.5);
    
    float scanline = sin(uv.y * RENDERSIZE.y * 0.5 + t * 10.0) * 0.1;
    finalColor += vec3(scanline);
    
    float rim = smoothstep(0.7, 0.1, r);
    finalColor += neonCol * rim * 0.3 * glowIntensity;
    
    gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}

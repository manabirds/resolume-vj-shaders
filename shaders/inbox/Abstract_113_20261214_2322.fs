/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.0, "MAX": 8.0 },
    { "NAME": "warpComplexity", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float plasmaNoise(vec2 p, vec2 tCirc) {
    float a = sin(p.x * 2.0 + tCirc.x) + cos(p.y * 2.0 + tCirc.y);
    float b = sin(length(p * 3.0) + tCirc.y * 2.0);
    return (a + b) * 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float normTime = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 tCirc = vec2(cos(normTime), sin(normTime));
    
    float dist = length(uv);
    float angle = atan(uv.y, uv.x) + dist * vortexTwist;
    vec2 warpedUV = vec2(cos(angle), sin(angle)) * dist;
    
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * audioBass * 0.4;
    
    vec2 q = vec2(0.0);
    q.x = plasmaNoise(warpedUV * warpComplexity + tCirc, tCirc);
    q.y = plasmaNoise(warpedUV * warpComplexity - tCirc, tCirc);
    
    vec2 r = vec2(0.0);
    r.x = plasmaNoise(warpedUV + 2.0 * q + tCirc * 0.5, tCirc);
    r.y = plasmaNoise(warpedUV + 2.0 * q - tCirc * 0.5, tCirc);
    
    float v = plasmaNoise(warpedUV + r * (1.5 + beatPulse), tCirc);
    
    float hue = fract(hueShift + v * 0.3 + dist * 0.2);
    float sat = 0.85;
    float val = smoothstep(-0.8, 0.9, v) * glowIntensity;
    
    vec3 col = hsv2rgb(vec3(hue, sat, val));
    col += hsv2rgb(vec3(hue + 0.33, 0.9, pow(max(0.0, v), 3.0) * 0.5));
    
    gl_FragColor = vec4(col, 1.0);
}

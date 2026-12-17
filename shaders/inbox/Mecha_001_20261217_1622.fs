/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uComplexity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
    float audio = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.0);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float gear1 = sin(a * uComplexity + t) * 0.03 + 0.35;
    float gear2 = sin(-a * (uComplexity * 0.5) - t * 1.5) * 0.04 + 0.22;
    
    float ring1 = smoothstep(0.01, 0.02, abs(r - gear1));
    float ring2 = smoothstep(0.01, 0.02, abs(r - gear2));
    
    float core = smoothstep(0.15 + audio * 0.05, 0.0, r);
    vec3 coreColor = vec3(0.1, 0.8, 1.0) * core * 2.0;
    
    vec3 metalColor = vec3(0.7, 0.75, 0.8) * ((1.0 - ring1) + (1.0 - ring2));
    float reticle = smoothstep(0.002, 0.005, abs(uv.x)) * smoothstep(0.002, 0.005, abs(uv.y));
    
    vec3 col = metalColor + coreColor + vec3(1.0 - reticle) * vec3(1.0, 0.3, 0.1);
    col += 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + r * 10.0 + hueShift * 6.28);
    col *= uGlow;
    
    gl_FragColor = vec4(col, 1.0);
}

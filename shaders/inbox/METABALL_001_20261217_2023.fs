/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    int count = int(uBlobCount + 0.5);
    
    for (int i = 0; i < 10; i++) {
        if (i >= count) break;
        float fi = float(i);
        vec2 center = vec2(
            cos(t * (0.8 + fi * 0.2) + fi * 1.5) * 0.4,
            sin(t * (0.6 + fi * 0.3) + fi * 2.0) * 0.3
        );
        vec2 d = uv - center;
        float r2 = dot(d, d) + 0.001;
        float radius = (0.04 + fi * 0.005) * (1.0 + audio * 0.3);
        float val = radius / r2;
        phi += val;
        grad -= 2.0 * d * val / r2;
    }
    
    float mask = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, phi);
    vec3 normal = normalize(vec3(grad, 1.0));
    vec3 view = vec3(0.0, 0.0, 1.0);
    vec3 ref = reflect(-view, normal);
    
    vec3 chrome = 0.5 + 0.5 * cos(ref.z * 6.28318 * uChromeContrast + vec3(0.0, 1.0, 2.0));
    float rim = pow(1.0 - max(dot(view, normal), 0.0), 3.0);
    vec3 rimCol = mix(vec3(0.0, 1.0, 1.0), vec3(1.0, 0.0, 1.0), sin(t) * 0.5 + 0.5);
    
    vec3 col = mix(vec3(0.05), chrome, mask);
    col += rimCol * rim * mask * 2.0;
    
    gl_FragColor = vec4(col, 1.0);
}

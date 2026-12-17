/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
    float audio = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    int count = int(uBlobCount + 0.5);
    
    for (int i = 0; i < 10; i++) {
        if (i >= count) break;
        float fi = float(i);
        vec2 center = vec2(
            cos(t * (0.8 + fi * 0.2) + fi * 1.5) * 0.45,
            sin(t * (0.7 + fi * 0.3) + fi * 2.1) * 0.35
        );
        vec2 d = uv - center;
        float r2 = 0.035 + 0.015 * sin(fi + t) + audio * 0.02;
        float distSq = dot(d, d) + 0.0001;
        float val = r2 / distSq;
        phi += val;
        grad -= 2.0 * r2 * d / (distSq * distSq);
    }
    
    float threshold = 1.0 / uSmoothness;
    float mask = smoothstep(threshold - 1.0, threshold + 1.0, phi);
    
    vec3 col = vec3(0.01);
    if (mask > 0.001) {
        vec3 N = normalize(vec3(-grad, 8.0));
        vec3 V = vec3(0.0, 0.0, 1.0);
        vec3 R = reflect(-V, N);
        
        float env = 0.5 + 0.5 * sin(R.x * 4.0 + R.y * 3.0 + t + hueShift * 6.28);
        vec3 chrome = vec3(pow(env, uChromeContrast));
        vec3 rimColor = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + R.z * 5.0 + hueShift * 6.28);
        float rim = pow(1.0 - max(0.0, dot(N, V)), 3.0);
        
        vec3 finalBlob = chrome * vec3(0.8, 0.9, 1.0) + rim * rimColor * 2.0;
        col = mix(col, finalBlob, mask);
    }
    
    gl_FragColor = vec4(col, 1.0);
}

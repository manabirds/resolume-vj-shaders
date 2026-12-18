/*{
  "ISFVSN": "2.0",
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
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    int maxBlobs = int(clamp(uBlobCount + 0.5, 3.0, 10.0));
    
    for (int i = 0; i < 10; i++) {
        if (i >= maxBlobs) break;
        float fi = float(i);
        float speed = 1.0 + fi * 0.25;
        float orbitR = 0.25 + fi * 0.035;
        vec2 center = vec2(sin(t * speed + fi * 1.3), cos(t * speed * 0.8 + fi * 0.9)) * orbitR;
        vec2 d = uv - center;
        float r2 = dot(d, d) + 0.004;
        float blobR = (0.016 + bass * 0.008);
        float pVal = blobR / r2;
        phi += pVal;
        grad -= 2.0 * blobR * d / (r2 * r2);
    }
    
    float edge = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, phi);
    vec3 norm = normalize(vec3(grad, 1.2));
    vec3 view = vec3(0.0, 0.0, 1.0);
    vec3 ref = reflect(-view, norm);
    
    vec3 env = 0.5 + 0.5 * cos(6.2831853 * (ref.y * 1.5 + vec3(0.0, 0.1, 0.2)) + t);
    vec3 rim = vec3(0.0, 0.85, 1.0) * pow(1.0 - max(dot(norm, view), 0.0), 3.0) * (1.5 + bass * 2.0);
    
    vec3 chrome = pow(env, vec3(uChromeContrast)) * 1.5 + rim;
    vec3 col = mix(vec3(0.02, 0.02, 0.04), chrome, edge);
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    
    gl_FragColor = vec4(col, 1.0);
}

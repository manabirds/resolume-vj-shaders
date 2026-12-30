/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Full-frame molten chrome globules fuse through stretched capillary necks before snapping apart into rebounding droplets dressed in razor-sharp analytical speculars and vivid neon rim reflections.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
    float kick = shapeAudio(uAudioLow);
    
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    
    // Closed loop orbit of mercury droplets
    for (int i = 0; i < 10; i++) {
        if (float(i) >= uBlobCount) continue;
        float fi = float(i);
        float speed = 1.0 + fi * 0.22;
        float rOrb = 0.35 + 0.12 * sin(fi * 2.3);
        vec2 c = vec2(cos(t * speed + fi * 1.5), sin(t * speed * 1.3 + fi * 0.9)) * rOrb;
        
        // Viscous fission impulse
        c += vec2(sin(t * 3.0 + fi), cos(t * 3.0 + fi)) * kick * 0.12;
        
        vec2 d = uv - c;
        float r2 = dot(d, d) + 0.004;
        float blobR2 = 0.045 + kick * 0.025;
        float invR2 = 1.0 / r2;
        float contrib = blobR2 * invR2;
        phi += contrib;
        grad -= 2.0 * d * blobR2 * (invR2 * invR2);
    }
    
    // Surface threshold
    float thresh = 1.0 / max(uSmoothness, 0.01);
    float iso = phi - thresh;
    
    // 3D pseudo normal construction
    float z = clamp(iso * 0.5, 0.0, 1.0);
    vec3 N = normalize(vec3(grad * 0.04, 1.0 - z));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 R = reflect(-V, N);
    
    // Studio cosine environment mapping
    vec3 chrome = 0.5 + 0.5 * cos(vec3(0.0, 0.33, 0.67) * 6.28318 + R.y * 3.14 * uChromeContrast);
    chrome += pow(max(dot(R, normalize(vec3(0.5, 0.8, 0.5))), 0.0), 32.0) * 1.5;
    
    // Neon cyan/magenta rim light
    float rim = pow(1.0 - max(dot(N, V), 0.0), 2.5);
    vec3 rimCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.1, 0.6), clamp(R.x * 0.5 + 0.5, 0.0, 1.0));
    
    vec3 finalCol = mix(vec3(0.02, 0.03, 0.05), chrome + rimCol * rim * 2.2, smoothstep(-0.1, 0.05, iso));
    finalCol *= (1.0 + kick * 0.4);
    
    // Layer 4 Main Visual: full-bleed solid alpha
    gl_FragColor = vec4(finalCol, 1.0);
}

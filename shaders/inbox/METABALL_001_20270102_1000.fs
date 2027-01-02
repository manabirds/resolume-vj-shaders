/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy liquid-chrome metaballs glide, fuse, and stretch elastically across the full frame with analytical normal shading, crisp specular domes, and vivid neon rim contours.",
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
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapeAudio(uAudioLow) + shapeAudio(audioBass) * 0.7;
    
    int count = int(clamp(uBlobCount + 0.5, 3.0, 10.0));
    float potential = 0.0;
    vec2 grad = vec2(0.0);
    
    for (int i = 0; i < 10; i++) {
        if (i >= count) break;
        float fi = float(i);
        float a1 = t * (0.8 + 0.15 * fi) + fi * 1.414;
        float a2 = t * (0.6 - 0.12 * fi) + fi * 2.314;
        vec2 center = vec2(sin(a1) * 0.55, cos(a2) * 0.35);
        
        vec2 d = uv - center;
        float r2 = dot(d, d) + 0.0001;
        float blobR = 0.035 + 0.015 * sin(fi * 3.14) + bass * 0.015;
        
        float val = blobR / r2;
        potential += val;
        grad -= 2.0 * d * (blobR / (r2 * r2));
    }
    
    float iso = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, potential);
    vec3 normal = normalize(vec3(grad * 0.04, 1.0));
    
    vec3 lightDir = normalize(vec3(0.5, 0.8, 1.0));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 ref = reflect(-viewDir, normal);
    
    float fresnel = pow(1.0 - max(dot(viewDir, normal), 0.0), 3.0);
    float spec = pow(max(dot(ref, lightDir), 0.0), 32.0 * uChromeContrast);
    
    vec3 cCyan = vec3(0.05, 0.9, 1.0);
    vec3 cViolet = vec3(0.8, 0.1, 0.9);
    vec3 studioEnv = mix(cCyan, cViolet, sin(ref.y * 4.0) * 0.5 + 0.5);
    
    vec3 col = studioEnv * (0.2 + 0.8 * spec) + vec3(spec * 1.5);
    col += cCyan * fresnel * 2.5;
    col *= iso;
    
    vec3 bg = vec3(0.01, 0.01, 0.03);
    col = mix(bg, col, iso);
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}

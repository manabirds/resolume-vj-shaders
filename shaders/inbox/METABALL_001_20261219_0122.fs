/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Liquid Chrome Neon Rim Metaballs",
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
vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    int count = int(uBlobCount + 0.5);
    float radiusBase = 0.06 + audioBoost * 0.04;
    
    for (int i = 0; i < 10; i++) {
        if (i >= count) break;
        float fi = float(i);
        vec2 center = vec2(
            sin(t * (1.0 + fi * 0.2) + fi * 1.5) * 0.45,
            cos(t * (0.8 + fi * 0.15) + fi * 2.1) * 0.3
        );
        vec2 d = uv - center;
        float d2 = dot(d, d) + 0.0001;
        float r2 = radiusBase * radiusBase;
        float val = r2 / d2;
        phi += val;
        grad -= 2.0 * r2 * d / (d2 * d2);
    }
    
    vec3 col = vec3(0.01, 0.01, 0.03);
    float iso = uSmoothness * 10.0;
    
    if (phi > iso) {
        vec3 N = normalize(vec3(grad, uChromeContrast));
        vec3 I = vec3(0.0, 0.0, -1.0);
        vec3 R = reflect(I, N);
        
        vec3 pal = cosinePalette(
            R.z * 0.5 + 0.5 + hueShift,
            vec3(0.5, 0.5, 0.5),
            vec3(0.5, 0.5, 0.5),
            vec3(1.0, 1.0, 1.0),
            vec3(0.0, 0.33, 0.67)
        );
        
        float fresnel = pow(1.0 - max(dot(-I, N), 0.0), 3.0);
        vec3 neonRim = vec3(0.0, 0.9, 1.0) * fresnel * (1.5 + audioBoost * 2.0);
        col = mix(pal, neonRim, fresnel * 0.7);
        col += vec3(pow(max(R.z, 0.0), 16.0)); // Specular
    }
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

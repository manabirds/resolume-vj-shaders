/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Chrome Liquid Metaballs",
  "DESCRIPTION": "Glossy liquid-chrome metaballs for Layer 4",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 cosinePalette(float t) {
    return vec3(0.5) + vec3(0.5) * cos(6.28318 * (vec3(1.0) * t + vec3(0.0, 0.33, 0.67)));
}

vec3 hueShift(vec3 color, float hue) {
    const vec3 k = vec3(0.57735, 0.57735, 0.57735);
    float cosAngle = cos(hue * 6.2831853);
    return color * cosAngle + cross(k, color) * sin(hue * 6.2831853) + k * dot(k, color) * (1.0 - cosAngle);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioExpand = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.15;
    
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    
    for (int i = 0; i < 10; i++) {
        if (float(i) >= uBlobCount) break;
        float fi = float(i);
        vec2 pos = vec2(sin(t + fi * 1.2) * 0.4, cos(t * 0.8 + fi * 1.5) * 0.3);
        vec2 d = uv - pos;
        float r2 = dot(d, d) + 0.001;
        float R = (0.08 + audioExpand);
        float val = (R * R) / r2;
        phi += val;
        grad -= 2.0 * (R * R) * d / (r2 * r2); // Analytical gradient
    }
    
    vec3 col = vec3(0.02);
    if (phi > (1.0 - uSmoothness)) {
        vec3 N = normalize(vec3(grad, 1.0));
        vec3 R = reflect(vec3(0.0, 0.0, -1.0), N);
        float refl = R.x * 0.5 + 0.5;
        col = cosinePalette(refl * uChromeContrast + t * 0.1);
        float rim = pow(1.0 - max(N.z, 0.0), 3.0);
        col += vec3(0.0, 0.8, 1.0) * rim * 1.5;
    }
    
    col = hueShift(col, hueShift);
    gl_FragColor = vec4(col, 1.0);
}

/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Liquid Chrome Metaballs Layer 4 Main Visual Loop",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.1, 0.45, 0.85);
    return a + b * cos(6.2831853 * (c * t + d));
}

vec3 hueRotate(vec3 col, float a) {
    vec3 k = vec3(0.57735);
    float c = cos(a * 6.2831853);
    return col * c + cross(k, col) * sin(a * 6.2831853) + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bassBoost = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 0.35;

    float phi = 0.0;
    vec2 grad = vec2(0.0);
    int count = int(uBlobCount + 0.5);

    for(int i = 0; i < 10; i++) {
        if(i >= count) break;
        float fi = float(i);
        float phaseShift = fi * 1.6180339;
        float radOrbit = 0.28 + 0.12 * sin(fi * 2.3 + phaseShift);
        vec2 center = vec2(cos(t + phaseShift), sin(t * 1.5 + phaseShift * 0.7)) * radOrbit;
        
        vec2 d = uv - center;
        float d2 = dot(d, d) + 0.003;
        float rBlob = (0.045 + 0.015 * sin(fi * 3.1 + t)) * (1.0 + bassBoost);
        float r2 = rBlob * rBlob;
        
        float contrib = r2 / d2;
        phi += contrib;
        grad -= 2.0 * r2 * d / (d2 * d2);
    }

    float surface = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, phi);
    vec3 bg = vec3(0.02, 0.02, 0.04) * (1.0 - length(uv));

    vec3 normal = normalize(vec3(grad * 0.08, 0.8));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 ref = reflect(-viewDir, normal);

    float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);
    float spec = pow(max(dot(ref, normalize(vec3(0.5, 0.8, 1.0))), 0.0), 24.0);
    
    vec3 chrome = palette(ref.y * 0.5 + ref.x * 0.3 + t * 0.1);
    chrome = pow(chrome, vec3(uChromeContrast));
    chrome += spec * vec3(1.2, 1.4, 1.6);

    vec3 rimColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.8), sin(t + uv.x) * 0.5 + 0.5);
    chrome += rimColor * (fresnel * (1.5 + bassBoost * 2.0));

    vec3 col = mix(bg, chrome, surface);
    col = hueRotate(col, uHueShift);

    gl_FragColor = vec4(col, 1.0);
}

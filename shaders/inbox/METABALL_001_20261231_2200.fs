/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Glossy metallic spheres merge and separate fluidly across the screen, outlined by intense neon-colored rim highlights and sharp specular reflections.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 }, { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 }, { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float rScale = 0.18 + 0.08 * audioBoost;
    
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    int count = int(uBlobCount + 0.5);
    
    for (int i = 0; i < 10; i++) {
        if (float(i) >= float(count)) continue;
        float fi = float(i);
        float angle = fi * 1.618 + t * (0.5 + 0.1 * fi);
        float radDist = 0.28 + 0.15 * sin(t * 0.7 + fi);
        vec2 center = vec2(cos(angle), sin(angle)) * radDist;
        
        vec2 d = uv - center;
        float d2 = dot(d, d) + 0.002;
        float r_i2 = rScale * rScale;
        float contrib = r_i2 / d2;
        phi += contrib;
        grad += -2.0 * r_i2 * d / (d2 * d2);
    }
    
    float threshold = 1.0 + uSmoothness;
    float mask = smoothstep(threshold - 0.08, threshold + 0.08, phi);
    
    vec3 col = vec3(0.0);
    if (mask > 0.01) {
        vec3 normal = normalize(vec3(grad, 0.6));
        vec3 lightDir = normalize(vec3(cos(t), sin(t), 1.2));
        float diff = max(dot(normal, lightDir), 0.0);
        vec3 refl = reflect(vec3(0.0, 0.0, -1.0), normal);
        float spec = pow(max(dot(refl, lightDir), 0.0), 16.0 * uChromeContrast);
        float rim = pow(1.0 - max(dot(normal, vec3(0.0, 0.0, 1.0)), 0.0), 3.0);
        
        vec3 baseCol = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.3, 0.5, 0.7) * phi + vec3(0.0, 0.33, 0.67)));
        col = baseCol * (0.3 + 0.7 * diff) + vec3(1.0, 0.9, 1.2) * spec;
        col += vec3(0.0, 0.9, 1.0) * rim * (1.2 + 2.0 * audioBoost);
    }
    
    gl_FragColor = vec4(col, 1.0);
}

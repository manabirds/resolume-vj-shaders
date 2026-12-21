/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing polar rose-curve lotus mandala on pure pitch-black background with wide negative space for Layer 3 LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    vec3 col = vec3(0.0);
    float audio = shapeAudio(uAudioLow);
    
    for (int i = 0; i < 5; i++) {
        if (float(i) >= uLayers) continue;
        float dir = (float(i) % 2.0 == 0.0) ? 1.0 : -1.0;
        float rotTheta = theta + t * dir * 0.5;
        float rose = 0.35 * abs(cos(uPetals * rotTheta));
        float d = abs(r - rose);
        float intensity = uGlow / max(d, 0.0001);
        
        vec3 layerCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.3, 0.9), float(i) / 4.0);
        col += layerCol * intensity * (0.5 + audio * 1.5);
    }
    
    col = smoothstep(0.02, 0.08, col);
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}

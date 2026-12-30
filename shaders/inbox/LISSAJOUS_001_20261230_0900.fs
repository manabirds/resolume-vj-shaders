/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Delicate harmonic Lissajous ribbons intertwine in continuous multidimensional drift, generating shimmering phosphor caustics wherever overlapping loops coincide.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398165;
    float audioBoost = shapeAudio(uAudioMid);
    
    float minDist = 10.0;
    for (int i = 0; i < 48; i++) {
        float pt = float(i) * 0.13089969 + t;
        float px = sin(uFreqA * pt + 1.57) * 0.45;
        float py = sin(uFreqB * pt) * 0.45;
        vec2 pos = vec2(px, py);
        minDist = min(minDist, length(uv - pos));
    }
    
    float intensity = uGlow / (minDist * minDist + 0.001);
    intensity *= (1.0 + audioBoost * 2.5);
    
    vec3 col = vec3(0.1, 0.95, 0.8) * intensity;
    if (mod(TIME, 16.0) > 8.0) col = vec3(0.8, 0.2, 1.0) * intensity;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(smoothstep(0.02, 0.08, luma) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

/*{ "ISFVSN": "2.0", "TYPE": "AUTOMATIC", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous parametric curves with afterglow trails.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float mid = shapeAudio(uAudioMid);
    
    float minDist = 10.0;
    float segDist = 0.0;
    
    for (int i = 0; i < 48; i++) {
        float ft = float(i) / 48.0 * 6.2831853;
        float curT = ft + t;
        vec2 p = vec2(
            sin(uFreqA * curT + 1.57) * 0.45,
            sin(uFreqB * curT) * 0.45
        );
        float d = length(uv - p);
        if (d < minDist) {
            minDist = d;
        }
    }
    
    float intensity = uGlow / (minDist * minDist + 0.001);
    intensity *= (1.0 + mid * 2.0);
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.9, 1.0) * intensity * 0.8;
    col += vec3(0.1, 1.0, 0.6) * intensity * 0.5;
    col += vec3(1.0) * pow(intensity, 1.5) * 0.3;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

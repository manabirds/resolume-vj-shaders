/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi-blast concentric shockwave with chromatic dispersion", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float audio = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    for (int i = 0; i < 4; i++) {
        if (float(i) < uWaves) {
            float phaseOffset = float(i) * 1.57079;
            float waveTime = mod(t + phaseOffset, 4.0) * (1.0 + audio * 0.5);
            float waveRadius = waveTime * 0.3;
            float noise = sin(a * 12.0 + t * 3.0) * uJaggedness;
            float dist = abs(r - waveRadius + noise);
            
            float red = smoothstep(0.08, 0.0, dist + uDispersion);
            float grn = smoothstep(0.08, 0.0, dist);
            float blu = smoothstep(0.08, 0.0, dist - uDispersion);
            
            vec3 waveCol = vec3(red, grn, blu) * (1.0 / (waveRadius + 0.2));
            col += waveCol * (1.0 - waveTime * 0.25);
        }
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}

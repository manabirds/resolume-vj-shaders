/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "CATEGORIES": [ "SHOCKWAVE", "Overlay" ], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Expanding concentric energy shockwaves with chromatic dispersion.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash9(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 4; i++) {
        if (float(i) >= uWaves) continue;
        float phaseOffset = float(i) * 1.5;
        float waveRadius = fract(t * 0.3 - phaseOffset * 0.25) * 0.8;
        float dist = abs(r - waveRadius);
        float spike = sin(theta * 12.0 + float(i)) * uJaggedness;
        float ring = smoothstep(0.03 + spike, 0.0, dist) * (1.0 - waveRadius / 0.8);
        
        col.r += ring * (1.0 + audio * 2.0);
        col.g += smoothstep(0.03 + spike, 0.0, abs(r - (waveRadius - uDispersion))) * (1.0 - waveRadius / 0.8);
        col.b += smoothstep(0.03 + spike, 0.0, abs(r - (waveRadius + uDispersion))) * (1.0 - waveRadius / 0.8);
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

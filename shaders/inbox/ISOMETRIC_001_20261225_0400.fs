/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Architectural isometric wireframe lattice with diagonal brightness wave.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 }, { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.05, "MAX": 0.8 }, { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tc = vec2(cos(t), sin(t));
    
    vec2 isoCoord = vec2(uv.x * 1.1547 - uv.y * 0.57735, uv.y * 1.1547) * uCellDensity;
    vec2 cell = floor(isoCoord);
    vec2 f = fract(isoCoord);
    
    float hash = fract(sin(dot(cell, vec2(12.9898, 78.233))) * 43758.5453);
    if (hash < uFillDropout) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    vec2 edge = abs(f - 0.5);
    float lineDist = max(edge.x, edge.y);
    float fw = max(fwidth(lineDist), 1e-4);
    float wire = 1.0 - smoothstep(0.42, 0.48 + fw * 2.0, lineDist);
    
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float wavePos = mod(TIME * uSpeed * 0.5 * uDirection + tc.x * 0.5, 2.0) - 1.0;
    float waveDist = abs((uv.x + uv.y) * 0.5 - wavePos);
    float wave = smoothstep(uWaveWidth, 0.0, waveDist) * (1.0 + audio * 2.0);
    
    vec3 col = vec3(0.1, 0.6, 1.0) * wire * uGlow + vec3(0.8, 0.95, 1.0) * wave;
    col /= (1.0 + col);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

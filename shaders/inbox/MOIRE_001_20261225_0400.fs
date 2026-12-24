/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Layer 3 high-contrast Moire interference pattern on pure black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tc = vec2(cos(t), sin(t));
    float r = length(uv);
    float audio = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    
    float wave1 = sin(r * uDensity - t * 4.0 + audio * 3.0);
    float rotX = uv.x * tc.x - uv.y * tc.y;
    float rotY = uv.x * tc.y + uv.y * tc.x;
    float grid = sin(rotX * uDensity * 0.75 + uOffset) * cos(rotY * uDensity * 0.75 - uOffset);
    
    float pattern = abs(wave1 * grid);
    float beam = exp(-pattern * uSharpness);
    
    vec3 col = vec3(beam * 0.1, beam * 0.8, beam);
    col /= (1.0 + col);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

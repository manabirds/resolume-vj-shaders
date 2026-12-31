/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Superimposed concentric circular wave lines and rotating parallel grid stripes generate hypnotic high-contrast interference fringe patterns across the display.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float fftShaped = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float concentric = sin(r * uDensity - t * 3.0 + fftShaped * 2.0);
    
    float c = cos(t * 0.5), s = sin(t * 0.5);
    mat2 rot = mat2(c, -s, s, c);
    vec2 rotUv = rot * uv;
    float parallel = sin((rotUv.x + uOffset) * uDensity * 0.8);
    
    float moire = abs(concentric * parallel);
    moire = pow(moire, uSharpness * 0.1);
    
    vec3 col = vec3(0.1, 0.8, 1.0) * moire * 1.8;
    col += vec3(0.8, 0.2, 0.9) * (1.0 - moire) * 0.5;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    col = col / (1.0 + col);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}

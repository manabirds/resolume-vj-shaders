/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vivid polariscope stress-fringe bands bloom across the outer viewport corners around a strictly black central aperture as shifting virtual load vectors compress and release the optical field.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float t = mod(TIME * uSpeed, 8.0);
    float bass = shapeAudio(audioBass) * uAudioGain;
    
    float stressField = (sin(uv.x * 5.0 + t) * cos(uv.y * 5.0 - t)) * 0.5 + 0.5;
    float fringes = sin((r * uFringeFreq + stressField * 4.0 + t * 2.0) * 3.14159);
    
    vec3 col = 0.5 + 0.5 * cos(fringes * 3.14159 + vec3(0.0, 1.05, 2.1));
    col *= smoothstep(0.1, 0.6, r) * uGlow * (1.0 + bass);
    
    float aperture = smoothstep(uCenterGap - 0.05, uCenterGap, r);
    col *= aperture;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}

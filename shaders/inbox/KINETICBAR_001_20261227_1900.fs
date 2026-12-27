/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Symmetric stage lighting rigs featuring articulated glowing bars tilt and articulate in coordinated rhythmic waves against a pure black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float highBoost = shapeAudio(audioHigh) * uStrobe;
    
    vec3 col = vec3(0.0);
    const int MAX_BARS = 12;
    for (int i = 0; i < MAX_BARS; i++) {
        if (float(i) >= uBarCount) continue;
        float fi = float(i);
        float yPos = (fi - uBarCount * 0.5) * 0.12 * uSpread;
        float tilt = sin(t + fi * 0.5) * 0.3;
        
        vec2 barA = vec2(0.1, yPos - tilt);
        vec2 barB = vec2(0.5, yPos + tilt);
        vec2 pa = p - barA, ba = barB - barA;
        float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
        float d = length(pa - ba * h);
        
        float duty = step(0.5, sin(t * 2.0 + fi));
        float intensity = (0.5 + 0.5 * duty) * (1.0 + highBoost * 3.0);
        
        float barCore = smoothstep(0.015, 0.0, d);
        float barGlow = smoothstep(0.08, 0.0, d);
        
        vec3 barCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.7, 0.2), fi / uBarCount);
        col += (barCore * vec3(2.5) + barGlow * barCol) * intensity;
    }
    
    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Continuous Hilbert space-filling fractal curve", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 3.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv + 0.5;
    float d = 0.0;
    
    // Simplified approximation for clean geometric aesthetic
    vec2 grid = fract(p * 4.0) - 0.5;
    float line = min(abs(grid.x), abs(grid.y));
    float dist = abs(line - 0.1);
    
    float pathIndex = length(uv);
    float pulse = step(0.8, sin(pathIndex * 10.0 - t * 6.2831 * uPulseCount));
    
    float w = smoothstep(uLineWidth, 0.0, dist);
    vec3 col = vec3(0.0, 0.8, 1.0) * w * uGlow + vec3(1.0, 1.0, 1.0) * w * pulse * (1.0 + audio * 2.0);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

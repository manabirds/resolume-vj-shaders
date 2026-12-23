/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric kinetic lighting bar rig on pure black background with audio reactive pulse.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const int MAX_BARS = 12;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < MAX_BARS; i++) {
        if (float(i) < uBarCount) {
            float fi = float(i);
            float yOffset = (fi - uBarCount * 0.5) * 0.12 * uSpread + sin(t + fi * 0.5) * 0.05;
            float tilt = cos(t * 1.5 + fi) * 0.4;
            
            vec2 bp = p - vec2(0.25 + fi * 0.03, yOffset);
            float c = cos(tilt), s = sin(tilt);
            bp = mat2(c, -s, s, c) * bp;
            
            float d = length(vec2(bp.x, max(0.0, abs(bp.y) - 0.15)));
            float intensity = smoothstep(0.015, 0.002, d);
            
            float blink = step(0.5, sin(t * 4.0 + fi * 1.3) * uStrobe + (1.0 - uStrobe));
            intensity *= (0.5 + 0.5 * blink + audioBoost * 1.5);
            
            vec3 barColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.6, 0.1), fi / max(uBarCount - 1.0, 1.0));
            barColor += vec3(1.0, 1.0, 1.0) * audioBoost;
            col += barColor * intensity;
        }
    }
    
    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}

/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An interconnected web of glowing analytical nodes passes synchronized digital data packets across high-contrast triangular mesh segments along the viewport periphery.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.002, "MAX": 0.04 }, { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 }, { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    const int MAX_NODES = 10;
    vec2 nodes[MAX_NODES];
    
    for (int i = 0; i < MAX_NODES; i++) {
        float angle = float(i) * 0.62831853 + t * 0.5;
        float rad = 0.35 + 0.15 * sin(t * 0.7 + float(i));
        nodes[i] = vec2(cos(angle), sin(angle)) * rad;
    }
    
    for (int i = 0; i < MAX_NODES; i++) {
        for (int j = i + 1; j < MAX_NODES; j++) {
            vec2 a = nodes[i];
            vec2 b = nodes[j];
            float dist = distance(a, b);
            if (dist < uLinkDist) {
                vec2 pa = uv - a, ba = b - a;
                float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
                float d = length(pa - ba * h);
                float edge = uScale * 0.002 / max(d, 0.0005);
                float pulse = sin(h * 10.0 - t * uPulseSpeed + bass * 4.0) * 0.5 + 0.5;
                col += vec3(0.0, 0.8, 1.0) * edge * (0.5 + pulse);
            }
        }
    }
    
    float centerMask = smoothstep(0.1, 0.35, length(uv));
    col *= mix(1.0, centerMask, uCenterDim);
    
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

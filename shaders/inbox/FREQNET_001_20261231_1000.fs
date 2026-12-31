/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous orbital nodes drift along sparse mathematical shells in deep black space, firing bright traveling signal packets across razor-thin dynamically reconnecting chord filaments.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.2, "MAX": 0.9 }, { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
precision mediump float;
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = TIME * uSpeed;
    vec3 col = vec3(0.0);
    const int MAX_NODES = 8;
    vec2 nodes[8];
    for (int i = 0; i < MAX_NODES; i++) {
        float fi = float(i);
        float angle = fi * 0.7853 + t * (0.2 + fi * 0.05);
        float rad = 0.3 + 0.3 * sin(t * 0.3 + fi);
        nodes[i] = vec2(cos(angle), sin(angle)) * rad;
    }
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    for (int i = 0; i < MAX_NODES; i++) {
        float dNode = length(uv - nodes[i]);
        col += vec3(0.0, 0.8, 1.0) * smoothstep(0.04, 0.0, dNode) * (1.0 + bass);
        for (int j = i + 1; j < MAX_NODES; j++) {
            float dLink = length(nodes[i] - nodes[j]);
            if (dLink < uLinkDist) {
                vec2 pa = uv - nodes[i], ba = nodes[j] - nodes[i];
                float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
                float lineDist = length(pa - ba * h);
                float pulse = smoothstep(0.02, 0.0, abs(fract(h * 3.0 - t * uPulseSpeed) - 0.5) - 0.2);
                col += vec3(0.2, 0.5, 1.0) * smoothstep(0.015, 0.003, lineDist) * (0.5 + pulse);
            }
        }
    }
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma) * (1.0 - uCenterDim * smoothstep(0.5, 0.0, length(uv)));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

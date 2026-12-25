/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Frequency network constellation with audio-reactive pulses.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const int MAX_NODES = 12;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec3 col = vec3(0.0);
    vec2 nodes[MAX_NODES];
    for (int i = 0; i < MAX_NODES; i++) {
        float fi = float(i);
        float angle = fi * 6.2831853 / float(MAX_NODES) + t * 0.5;
        float rad = 0.3 + 0.15 * sin(t + fi * 1.5);
        nodes[i] = vec2(cos(angle), sin(angle)) * rad;
    }
    for (int i = 0; i < MAX_NODES; i++) {
        float d = length(uv - nodes[i]);
        col += vec3(0.1, 0.6, 1.0) * (uGlow * 0.01 / (d * d + 0.001));
        for (int j = i + 1; j < MAX_NODES; j++) {
            float dist = distance(nodes[i], nodes[j]);
            if (dist < uLinkDist) {
                vec2 pa = uv - nodes[i], ba = nodes[j] - nodes[i];
                float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
                float lineDist = length(pa - ba * h);
                float edge = smoothstep(0.005, 0.0, lineDist);
                float pulse = sin(t * uPulseSpeed + float(i + j));
                if (pulse > 0.8) edge *= 2.0;
                col += vec3(0.2, 0.8, 1.0) * edge * (1.0 - dist / uLinkDist);
            }
        }
    }
    col *= (1.0 + shapeAudio(uAudioLow) * 2.0);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

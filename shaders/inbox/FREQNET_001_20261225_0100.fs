/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Frequency node constellation with laser pulses on pure black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.002, "MAX": 0.03 }, { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    const int MAX_NODES = 12;
    vec2 nodes[MAX_NODES];
    for(int i = 0; i < MAX_NODES; i++) {
        float fi = float(i) * 0.52359878;
        nodes[i] = vec2(cos(fi * uScale + t) * 0.4, sin(fi * uScale * 1.3 - t * 0.7) * 0.4);
    }
    float audio = shapeAudio(uAudioLow);
    for(int i = 0; i < MAX_NODES; i++) {
        float dNode = length(uv - nodes[i]);
        col += vec3(0.0, 0.9, 1.0) * (uGlow / (dNode + 0.01)) * (1.0 + audio);
        for(int j = i + 1; j < MAX_NODES; j++) {
            float dLink = length(nodes[i] - nodes[j]);
            if(dLink < uLinkDist) {
                vec2 ba = nodes[j] - nodes[i];
                vec2 pa = uv - nodes[i];
                float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
                float dSeg = length(pa - ba * h);
                float pulse = fract(t * uPulseSpeed - float(i) * 0.2);
                float pGlow = smoothstep(0.05, 0.0, abs(h - pulse));
                col += vec3(0.8, 0.2, 1.0) * (uGlow / (dSeg + 0.005)) * (0.5 + pGlow);
            }
        }
    }
    float centerMask = smoothstep(uCenterDim, uCenterDim + 0.2, length(uv));
    col *= centerMask;
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
